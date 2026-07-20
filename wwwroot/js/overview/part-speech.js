// part-speech.js - Text-to-Speech and speech practice utilities

let activeRecognizer = null;
let activeRecordContext = null;

function speak(text, lang) {
    if (!text || !('speechSynthesis' in window)) return;
    const utt = new SpeechSynthesisUtterance(text);
    utt.lang = lang || 'ja-JP';
    utt.rate = 0.8;
    speechSynthesis.cancel();
    speechSynthesis.speak(utt);
}

function toggleRecord(btnId, statusId, questionText, resultId, isPassage, expectedAnswer) {
    const btn = document.getElementById(btnId);
    const status = document.getElementById(statusId);
    if (!btn || !status) return;

    if (btn.classList.contains('recording')) {
        status.textContent = 'Đang xử lý nhận xét...';
        if (activeRecognizer) activeRecognizer.stop();
        return;
    }

    const SR = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!SR) {
        showToast('Trình duyệt không hỗ trợ ghi âm. Hãy dùng Chrome.', 'error');
        return;
    }

    const rec = new SR();
    rec.lang = 'ja-JP';
    rec.continuous = true;
    rec.interimResults = true;
    activeRecognizer = rec;
    activeRecordContext = {
        btnId,
        statusId,
        questionText,
        resultId,
        isPassage,
        expectedAnswer: expectedAnswer || '',
        finalText: ''
    };

    btn.classList.add('recording');
    status.textContent = 'Đang nghe... bấm lại để dừng';
    showLiveRecordPanel(resultId, questionText, '', isPassage, true);

    rec.onresult = (event) => {
        let finalText = activeRecordContext?.finalText || '';
        let interimText = '';

        for (let i = event.resultIndex; i < event.results.length; i++) {
            const text = event.results[i][0]?.transcript || '';
            if (event.results[i].isFinal) finalText += text;
            else interimText += text;
        }

        activeRecordContext.finalText = finalText;
        const displayText = (finalText + interimText).trim();
        showLiveRecordPanel(resultId, questionText, displayText, isPassage, true);
    };

    rec.onerror = (e) => {
        btn.classList.remove('recording');
        status.textContent = 'Lỗi ghi âm: ' + e.error;
        showRecordError(resultId, e.error);
        activeRecognizer = null;
        activeRecordContext = null;
    };

    rec.onend = async () => {
        btn.classList.remove('recording');
        activeRecognizer = null;

        const ctx = activeRecordContext;
        activeRecordContext = null;
        if (!ctx) return;

        const transcript = (ctx.finalText || '').trim();
        if (!transcript) {
            status.textContent = 'Chưa nghe được nội dung';
            showRecordError(resultId, 'Không nhận được nội dung tiếng Nhật. Hãy thử nói chậm và rõ hơn.');
            return;
        }

        status.textContent = 'Đã ghi âm xong';
        showLiveRecordPanel(resultId, questionText, transcript, isPassage, false, true);
        await evaluateRecordWithAI(resultId, transcript, questionText, isPassage, ctx.expectedAnswer);
    };

    rec.start();
}

function showLiveRecordPanel(resultId, sampleText, transcript, isPassage, isListening, isEvaluating) {
    const el = document.getElementById(resultId);
    if (!el) return;

    el.style.display = 'block';
    el.classList.remove('hidden');
    el.innerHTML = `
        <div style="background:#f8feff;border:1.5px solid rgba(14,165,233,0.28);border-radius:16px;padding:14px;box-shadow:0 8px 24px rgba(14,165,233,0.08)">
            <div style="display:flex;align-items:center;justify-content:space-between;gap:10px;margin-bottom:10px">
                <div style="display:flex;align-items:center;gap:8px">
                    <span style="width:28px;height:28px;border-radius:999px;background:${isListening ? '#fee2e2' : '#e0f2fe'};display:inline-flex;align-items:center;justify-content:center">${isListening ? '🎙️' : '✓'}</span>
                    <div>
                        <div style="color:#0f172a;font-size:13px;font-weight:800">${isListening ? 'Đang nhập bằng giọng nói' : 'Transcript của bạn'}</div>
                        <div style="color:#64748b;font-size:11px">${isListening ? 'Nội dung sẽ hiện dần khi bạn đọc' : 'AI đang/đã so sánh với nội dung mẫu'}</div>
                    </div>
                </div>
                <button onclick="document.getElementById('${escapeAttr(resultId)}').style.display='none'"
                        style="font-size:12px;color:#64748b;border:1px solid #e2e8f0;background:#fff;cursor:pointer;padding:5px 10px;border-radius:8px">
                    Đóng
                </button>
            </div>

            ${isPassage ? `
                <div style="background:#fff;border:1px solid #e2e8f0;border-radius:12px;padding:10px;margin-bottom:10px">
                    <div style="color:#0891b2;font-size:11px;font-weight:800;text-transform:uppercase;letter-spacing:.06em;margin-bottom:6px">Đoạn mẫu</div>
                    <div style="color:#334155;font-size:13px;line-height:1.7;white-space:pre-wrap">${escapeHtml(sampleText)}</div>
                </div>` : ''}

            <div style="background:#fff;border:1px solid ${transcript ? '#bae6fd' : '#e2e8f0'};border-radius:12px;padding:10px">
                <div style="color:#0891b2;font-size:11px;font-weight:800;text-transform:uppercase;letter-spacing:.06em;margin-bottom:6px">Bạn đang đọc</div>
                <div style="color:${transcript ? '#111827' : '#94a3b8'};font-size:15px;font-weight:700;line-height:1.8;white-space:pre-wrap;min-height:28px">
                    ${transcript ? escapeHtml(transcript) : 'Đang chờ giọng nói...'}
                </div>
            </div>

            <div id="${escapeAttr(resultId)}-ai" style="margin-top:10px">
                ${isEvaluating ? renderAiLoading() : ''}
            </div>
        </div>`;
}

async function evaluateRecordWithAI(resultId, transcript, sampleText, isPassage, expectedAnswer) {
    const aiEl = document.getElementById(resultId + '-ai');
    if (aiEl) aiEl.innerHTML = renderAiLoading();

    try {
        const payload = isPassage
            ? {
                QuestionText: 'Học viên đọc lại đoạn văn tiếng Nhật. Hãy so sánh transcript với đoạn mẫu.',
                ExpectedAnswer: sampleText,
                UserAnswer: transcript
            }
            : {
                QuestionText: sampleText,
                ExpectedAnswer: expectedAnswer || null,
                UserAnswer: transcript
            };

        const data = await apiFetch('/api/ai/evaluate-text-answer', {
            method: 'POST',
            body: JSON.stringify(payload)
        });
        const result = data?.result || data?.Result || {};
        renderAiRecordResult(resultId, result);
    } catch (err) {
        console.error(err);
        const target = document.getElementById(resultId + '-ai');
        if (target) {
            target.innerHTML = `
                <div style="background:#fff7ed;border:1px solid #fed7aa;color:#9a3412;border-radius:12px;padding:10px;font-size:13px">
                    AI chưa thể nhận xét lúc này. Bạn vẫn có thể xem transcript phía trên.
                </div>`;
        }
    }
}

function renderAiRecordResult(resultId, result) {
    const target = document.getElementById(resultId + '-ai');
    if (!target) return;

    const score = Number(result.Score ?? result.score ?? 0);
    const feedback = result.Feedback || result.feedback || 'AI chưa có nhận xét.';
    const correction = result.Correction || result.correction || '';
    const notes = result.GrammarNotes || result.grammarNotes || '';

    target.innerHTML = `
        <div style="background:#f0fdf4;border:1px solid #bbf7d0;border-radius:12px;padding:12px">
            <div style="display:flex;align-items:center;justify-content:space-between;gap:10px;margin-bottom:8px">
                <div style="color:#166534;font-size:12px;font-weight:900;text-transform:uppercase;letter-spacing:.06em">AI nhận xét</div>
                <div style="background:#dcfce7;color:#15803d;border:1px solid #86efac;border-radius:999px;padding:3px 10px;font-size:12px;font-weight:900">${score}/10</div>
            </div>
            <div style="color:#14532d;font-size:13px;line-height:1.6">${escapeHtml(feedback)}</div>
            ${correction ? `<div style="margin-top:8px;color:#065f46;font-size:13px;line-height:1.6"><strong>Gợi ý sửa:</strong> ${escapeHtml(correction)}</div>` : ''}
            ${notes ? `<div style="margin-top:8px;color:#475569;font-size:12px;line-height:1.6"><strong>Ghi chú:</strong> ${escapeHtml(notes)}</div>` : ''}
        </div>`;
}

function renderAiLoading() {
    return `
        <div style="background:#f8fafc;border:1px solid #e2e8f0;border-radius:12px;padding:10px;color:#64748b;font-size:13px;display:flex;align-items:center;gap:8px">
            <span style="width:14px;height:14px;border:2px solid #82DAE6;border-top-color:transparent;border-radius:999px;display:inline-block;animation:spin .8s linear infinite"></span>
            AI đang so sánh với nội dung mẫu...
        </div>`;
}

function showRecordError(resultId, message) {
    const el = document.getElementById(resultId);
    if (!el) return;
    el.style.display = 'block';
    el.classList.remove('hidden');
    el.innerHTML = `
        <div style="background:#fff7ed;border:1.5px solid #fed7aa;color:#9a3412;border-radius:12px;padding:12px;font-size:13px">
            ${escapeHtml(message)}
        </div>`;
}

function escapeHtml(value) {
    return String(value || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function escapeAttr(value) {
    return escapeHtml(value).replace(/`/g, '&#96;');
}

window.speak = speak;
window.toggleRecord = toggleRecord;

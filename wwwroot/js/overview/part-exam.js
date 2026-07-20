// ══════════════════════════════════════════════════════════════════════════════
// part-exam.js — Exam module — 100% inline styles (no Tailwind)
// ══════════════════════════════════════════════════════════════════════════════

let examAnswers   = {};
let examSubmitted = false;
let examQuestionSnapshot = [];
let examResultDetails = [];

// ── Load exam list ────────────────────────────────────────────────────────────
async function loadExamList() {
    const type     = currentPartType;
    const endpoint = (type === 'MIDDLE_EXAM')
        ? '/api/exams/middle/' + overviewPartId
        : '/api/exams/final/'  + overviewPartId;
    try {
        const data  = await apiFetch(endpoint);
        const exams = data?.Result || [];
        const cfg   = TYPE_CONFIG[type] || TYPE_CONFIG.EXAM;

        if (!exams.length) {
            showContent(`
                <div style="display:flex;flex-direction:column;align-items:center;justify-content:center;
                            padding:80px 24px;background:#fff;border-radius:20px;border:2px solid #e5e7eb;text-align:center">
                    <div style="font-size:56px;margin-bottom:16px">${cfg.icon}</div>
                    <div style="font-size:18px;font-weight:800;color:#111827;margin-bottom:8px">${currentPartTitle}</div>
                    <p style="color:#9ca3af;font-size:14px;margin:0">Chưa có đề thi nào.</p>
                </div>`);
            return;
        }

        let html = `
        <!-- Header banner -->
        <div style="background:linear-gradient(135deg,${cfg.accentBg},rgba(255,255,255,0.5));
                    border:2px solid ${cfg.accent}44;border-radius:20px;padding:22px 26px;
                    margin-bottom:24px;position:relative;overflow:hidden">
            <div style="position:absolute;right:-20px;top:-20px;width:120px;height:120px;
                        border-radius:50%;background:rgba(255,255,255,0.2)"></div>
            <div style="display:flex;align-items:center;gap:16px;position:relative">
                <div style="width:56px;height:56px;border-radius:16px;background:#fff;border:2px solid ${cfg.accent}44;
                            display:flex;align-items:center;justify-content:center;font-size:28px;
                            box-shadow:0 2px 8px rgba(0,0,0,0.08)">${cfg.icon}</div>
                <div>
                    <div style="font-size:11px;font-weight:800;letter-spacing:0.1em;text-transform:uppercase;
                                color:${cfg.accent};margin-bottom:4px">${cfg.label}</div>
                    <div style="font-size:20px;font-weight:900;color:#111827;line-height:1.2">${currentPartTitle}</div>
                    <div style="font-size:13px;color:#6b7280;margin-top:4px">${exams.length} đề thi · Chọn để làm bài</div>
                </div>
            </div>
        </div>

        <div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:20px">`;

        exams.forEach((exam, i) => {
            const qCount = (exam.Questions || []).length;
            html += `
            <div onclick='startExam(${JSON.stringify(exam).replace(/'/g,"&#39;")}, "${type}")'
                 style="background:#fff;border:2px solid #e5e7eb;border-radius:20px;padding:22px;
                        cursor:pointer;display:flex;flex-direction:column;gap:16px;
                        box-shadow:0 2px 8px rgba(0,0,0,0.05);transition:all 0.25s;
                        position:relative;overflow:hidden"
                 onmouseover="this.style.borderColor='${cfg.accent}88';this.style.transform='translateY(-5px)';
                              this.style.boxShadow='0 12px 36px ${cfg.accent}33'"
                 onmouseout="this.style.borderColor='#e5e7eb';this.style.transform='translateY(0)';
                             this.style.boxShadow='0 2px 8px rgba(0,0,0,0.05)'">
                <!-- top accent bar -->
                <div style="position:absolute;top:0;left:0;right:0;height:4px;
                            background:linear-gradient(90deg,${cfg.accent},${cfg.accentBg.replace('0.08)','0.6)') || cfg.accent});
                            border-radius:20px 20px 0 0"></div>
                <!-- icon + number -->
                <div style="display:flex;align-items:flex-start;justify-content:space-between;margin-top:4px">
                    <div style="width:50px;height:50px;border-radius:14px;font-size:24px;
                                display:flex;align-items:center;justify-content:center;
                                background:${cfg.accentBg};border:2px solid ${cfg.accent}44">${cfg.icon}</div>
                    <span style="font-size:11px;font-weight:800;padding:4px 10px;border-radius:999px;
                                 background:${cfg.accentBg};color:${cfg.accent}">Đề #${i + 1}</span>
                </div>
                <!-- Title + desc -->
                <div>
                    <div style="font-size:15px;font-weight:900;color:#111827;line-height:1.3;margin-bottom:6px">
                        ${exam.ExamTitle || exam.Title || 'Đề thi ' + (i + 1)}
                    </div>
                    <div style="font-size:13px;color:#6b7280">
                        ${exam.Description || 'Làm bài để đánh giá kiến thức của bạn'}
                    </div>
                </div>
                <!-- CTA footer -->
                <div style="display:flex;align-items:center;justify-content:space-between;
                            padding-top:12px;border-top:1.5px solid #f3f4f6">
                    <span style="font-size:12px;color:#9ca3af;display:flex;align-items:center;gap:4px">
                        📋 ${qCount} câu hỏi
                    </span>
                    <span style="font-size:13px;font-weight:800;color:${cfg.accent};display:flex;align-items:center;gap:4px">
                        Làm ngay
                        <svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M9 5l7 7-7 7"/>
                        </svg>
                    </span>
                </div>
            </div>`;
        });

        html += `</div>`;
        showContent(html);
    } catch (e) {
        showError('Lỗi tải đề thi: ' + e.message);
    }
}

// ── Start exam ────────────────────────────────────────────────────────────────
function startExam(exam, type) {
    selectedGroup = exam;
    examAnswers   = {};
    examSubmitted = false;
    examResultDetails = [];
    const questions = exam.Questions || [];
    examQuestionSnapshot = questions;
    const cfg = TYPE_CONFIG[type] || TYPE_CONFIG.EXAM;

    switchToDetail(`
        <button onclick="backToList()"
                style="display:inline-flex;align-items:center;gap:6px;color:#6b7280;font-size:14px;
                       font-weight:600;background:none;border:none;cursor:pointer;margin-bottom:24px;
                       padding:8px 14px;border-radius:12px;transition:all 0.15s"
                onmouseover="this.style.background='#f0f9ff';this.style.color='#0891b2'"
                onmouseout="this.style.background='none';this.style.color='#6b7280'">
            <svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7"/>
            </svg>
            Quay lại danh sách
        </button>

        <!-- Exam info card -->
        <div style="background:#fff;border:2px solid #e5e7eb;border-radius:20px;padding:22px 24px;
                    margin-bottom:20px;box-shadow:0 2px 8px rgba(0,0,0,0.04)">
            <div style="font-size:11px;font-weight:800;letter-spacing:0.1em;text-transform:uppercase;
                        color:${cfg.accent};margin-bottom:6px">${cfg.icon} ${cfg.label}</div>
            <div style="font-size:19px;font-weight:900;color:#111827;margin-bottom:4px">
                ${exam.ExamTitle || exam.Title || 'Bài kiểm tra'}
            </div>
            ${exam.Description ? `<div style="font-size:13px;color:#6b7280;margin-bottom:14px">${exam.Description}</div>` : '<div style="margin-bottom:14px"></div>'}
            <div style="display:flex;align-items:center;gap:12px">
                <div style="flex:1;height:6px;background:#e5e7eb;border-radius:999px;overflow:hidden">
                    <div id="epf" style="height:100%;width:0%;background:linear-gradient(90deg,${cfg.accent}88,${cfg.accent});
                                         border-radius:999px;transition:width 0.4s ease"></div>
                </div>
                <span id="eplabel" style="font-size:13px;font-weight:700;color:#6b7280;flex-shrink:0">0 / ${questions.length}</span>
            </div>
        </div>

        <!-- Questions -->
        <div id="questions-list" style="display:flex;flex-direction:column;gap:14px">
            ${questions.map((q, i) => renderExamQ(q, i, cfg)).join('')}
        </div>

        <!-- Submit -->
        <div style="margin-top:28px" id="submit-area">
            <button onclick='submitExam(${exam.Id}, "${type}", ${questions.length})' id="btn-submit"
                    style="width:100%;padding:16px;border-radius:16px;border:none;cursor:pointer;
                           font-size:15px;font-weight:800;color:#fff;display:flex;align-items:center;justify-content:center;gap:10px;
                           background:linear-gradient(135deg,${cfg.accent}cc,${cfg.accent});
                           box-shadow:0 8px 24px ${cfg.accent}44;transition:all 0.2s"
                    onmouseover="this.style.transform='scale(1.01)'"
                    onmouseout="this.style.transform='scale(1)'">
                <svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7"/></svg>
                Nộp bài
            </button>
        </div>
        <div id="exam-result" style="display:none;margin-top:24px"></div>`);
}

// ── Render question card ──────────────────────────────────────────────────────
function renderExamQ(q, i, cfg) {
    cfg = cfg || TYPE_CONFIG[currentPartType] || TYPE_CONFIG.EXAM;
    const opts   = ['A', 'B', 'C', 'D'].filter(k => q['Option' + k]);
    const qType  = (q.QuestionType || '').toUpperCase();
    const isTF   = qType.includes('TRUE');
    const isFill = qType === 'FILL' || qType === 'FILL_IN_BLANK' || (!isTF && opts.length === 0);

    let optHtml = '';
    if (isTF) {
        optHtml = `<div style="display:flex;gap:10px;padding-left:40px">
            ${['True','False'].map(v => `
            <button class="exam-option" data-eid="${q.Id}" data-eopt="${v}"
                    onclick="pickExam(${q.Id},'${v}',this)"
                    style="flex:1;text-align:center;padding:11px 16px;border-radius:14px;
                           border:2px solid #e5e7eb;background:#fff;color:#374151;
                           font-size:14px;cursor:pointer;font-weight:600;transition:all 0.15s;
                           display:flex;align-items:center;justify-content:center;gap:8px">
                ${v === 'True'
                    ? '<svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7"/></svg> Đúng'
                    : '<svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"/></svg> Sai'}
            </button>`).join('')}
        </div>`;
    } else if (isFill) {
        optHtml = `<div style="padding-left:40px">
            <input type="text" placeholder="Nhập đáp án..."
                   id="fill-exam-${q.Id}"
                   oninput="examAnswers[${q.Id}]=this.value; refreshProgress((selectedGroup?.Questions||[]).length)"
                   style="width:100%;padding:12px 16px;border:2px solid #e5e7eb;border-radius:14px;
                          font-size:14px;color:#111827;background:#fff;box-sizing:border-box;
                          outline:none;font-family:inherit;transition:border-color 0.15s"
                   onfocus="this.style.borderColor='${cfg.accent}'"
                   onblur="this.style.borderColor='#e5e7eb'"/>
        </div>`;
    } else {
        optHtml = `<div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(220px,1fr));gap:10px;padding-left:40px">
            ${opts.map(k => `
            <button class="exam-option" data-eid="${q.Id}" data-eopt="${k}"
                    onclick="pickExam(${q.Id},'${k}',this)"
                    style="text-align:left;padding:11px 16px;border-radius:14px;
                           border:2px solid #e5e7eb;background:#fff;color:#374151;
                           font-size:14px;cursor:pointer;font-weight:500;transition:all 0.15s;
                           display:flex;align-items:center;gap:8px">
                <span style="font-size:13px;font-weight:900;color:${cfg.accent};flex-shrink:0">${k}.</span>
                <span>${q['Option' + k]}</span>
            </button>`).join('')}
        </div>`;
    }

    return `
    <div id="eq-${q.Id}"
         style="background:#fff;border:2px solid #e5e7eb;border-radius:20px;padding:20px 22px;
                box-shadow:0 2px 8px rgba(0,0,0,0.04);transition:all 0.2s">
        <div style="display:flex;align-items:flex-start;gap:12px;margin-bottom:18px">
            <span style="width:32px;height:32px;border-radius:50%;flex-shrink:0;font-size:13px;font-weight:900;
                         background:${cfg.accentBg};color:${cfg.accent};border:2px solid ${cfg.accent}44;
                         display:flex;align-items:center;justify-content:center;margin-top:1px">${i + 1}</span>
            <p style="color:#111827;font-size:15px;font-weight:600;line-height:1.6;margin:0;flex:1">
                ${q.Content || q.QuestionContent || ''}
            </p>
        </div>
        ${optHtml}
    </div>`;
}

// ── Pick answer ───────────────────────────────────────────────────────────────
function pickExam(qId, opt, btn) {
    document.querySelectorAll(`[data-eid="${qId}"]`).forEach(b => {
        b.style.borderColor  = '#e5e7eb';
        b.style.background   = '#fff';
        b.style.color        = '#374151';
        b.style.boxShadow    = 'none';
    });
    btn.style.borderColor = '#0ea5e9';
    btn.style.background  = 'rgba(130,218,230,0.1)';
    btn.style.color       = '#0891b2';
    btn.style.boxShadow   = '0 0 0 3px rgba(130,218,230,0.15)';
    examAnswers[qId] = opt;
    refreshProgress((selectedGroup?.Questions || []).length);
    // Highlight card
    const card = document.getElementById('eq-' + qId);
    if (card) { card.style.borderColor = 'rgba(130,218,230,0.5)'; card.style.boxShadow = '0 4px 16px rgba(130,218,230,0.12)'; }
}

// ── Progress ──────────────────────────────────────────────────────────────────
function refreshProgress(total) {
    const answered = Object.keys(examAnswers).length;
    const pct = total ? Math.round(answered / total * 100) : 0;
    const f = document.getElementById('epf');
    const l = document.getElementById('eplabel');
    if (f) f.style.width = pct + '%';
    if (l) l.textContent = answered + ' / ' + total;
}

// ── Submit ────────────────────────────────────────────────────────────────────
async function submitExam(examId, type, totalQ) {
    if (examSubmitted) return;
    const answered = Object.keys(examAnswers).length;
    if (answered < totalQ) {
        const ok = await showConfirm(
            'Chưa trả lời hết',
            `Bạn mới trả lời ${answered}/${totalQ} câu. Bạn có muốn nộp bài ngay?`,
            'warning'
        );
        if (!ok) return;
    }

    const btn = document.getElementById('btn-submit');
    if (btn) {
        btn.innerHTML = '<div style="display:inline-flex;align-items:center;gap:8px"><div style="width:16px;height:16px;border:2px solid rgba(255,255,255,0.4);border-top-color:#fff;border-radius:50%;animation:spin .7s linear infinite"></div>Đang chấm...</div>';
        btn.disabled = true;
    }

    const payload = Object.entries(examAnswers).map(([id, ans]) => ({
        QuestionId: parseInt(id), Answer: String(ans).trim()
    }));

    try {
        const submitEndpoint = type === 'MIDDLE_EXAM'
            ? '/api/exams/middle/' + examId + '/submit'
            : '/api/exams/final/' + examId + '/submit';
        const data   = await apiFetch(submitEndpoint, {
            method: 'POST', body: JSON.stringify(payload)
        });
        const result = data?.Result;
        if (result) {
            examSubmitted = true;
            examResultDetails = result.Details || [];
            renderExamResult(result, type);
            markAnswers(result.Details || []);
            const sa = document.getElementById('submit-area');
            if (sa) sa.style.display = 'none';
        } else {
            await showAlert('Lỗi nộp bài', data?.Message || JSON.stringify(data), 'error');
            if (btn) { btn.innerHTML = '<svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24" style="display:inline;margin-right:8px"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7"/></svg>Nộp bài'; btn.disabled = false; }
        }
    } catch (e) {
        await showAlert('Lỗi kết nối', 'Không thể kết nối tới máy chủ: ' + e.message, 'error');
        if (btn) { btn.innerHTML = '<svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24" style="display:inline;margin-right:8px"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M5 13l4 4L19 7"/></svg>Nộp bài'; btn.disabled = false; }
    }
}

// ── Render result ─────────────────────────────────────────────────────────────
function renderExamResult(r, type) {
    const cfg    = TYPE_CONFIG[type] || TYPE_CONFIG.EXAM;
    const pct    = r.ScorePercentage ?? Math.round((r.CorrectCount / r.TotalQuestions) * 100);
    const passed = pct >= 50;
    const circ   = 2 * Math.PI * 40;
    const offset = circ - (pct / 100) * circ;
    const ringColor = pct >= 80 ? '#10b981' : pct >= 50 ? cfg.accent : '#ef4444';
    const passBg    = passed ? 'rgba(16,185,129,0.05)' : 'rgba(245,158,11,0.05)';

    const el = document.getElementById('exam-result');
    el.style.display = 'block';
    el.innerHTML = `
    <div style="background:#fff;border:2px solid #e5e7eb;border-radius:20px;overflow:hidden;box-shadow:0 2px 12px rgba(0,0,0,0.06)">
        <!-- Result header -->
        <div style="padding:28px 24px;text-align:center;background:linear-gradient(135deg,${passBg},white);
                    border-bottom:2px solid #f3f4f6">
            <div style="font-size:52px;margin-bottom:16px">${passed ? '🎉' : '💪'}</div>
            <!-- Score ring -->
            <div style="position:relative;width:112px;height:112px;margin:0 auto 16px">
                <svg viewBox="0 0 100 100" style="width:112px;height:112px;transform:rotate(-90deg)">
                    <circle cx="50" cy="50" r="40" fill="none" stroke="#f0f4f8" stroke-width="10"/>
                    <circle cx="50" cy="50" r="40" fill="none" stroke="${ringColor}" stroke-width="10"
                            stroke-linecap="round"
                            stroke-dasharray="${circ.toFixed(1)}" stroke-dashoffset="${offset.toFixed(1)}"
                            style="transition:stroke-dashoffset 1s ease"/>
                </svg>
                <div style="position:absolute;inset:0;display:flex;flex-direction:column;
                            align-items:center;justify-content:center">
                    <span style="font-size:24px;font-weight:900;color:${ringColor}">${pct}%</span>
                </div>
            </div>
            <div style="font-size:20px;font-weight:900;color:#111827;margin-bottom:6px">
                ${passed ? 'Xuất sắc!' : 'Cố gắng thêm!'}
            </div>
            <div style="font-size:14px;color:#6b7280">
                <strong style="color:#111827">${r.CorrectCount}</strong> / ${r.TotalQuestions} câu đúng
                · Điểm: <strong style="color:${ringColor}">${typeof r.Score === 'number' ? r.Score.toFixed(1) : pct + '%'}</strong>
            </div>
        </div>

        <!-- Actions -->
        <div style="padding:20px 24px;border-top:2px solid #f3f4f6;display:flex;gap:12px">
            <button onclick="backToList()"
                    style="flex:1;padding:12px;border-radius:14px;border:2px solid #e5e7eb;
                           background:#fff;color:#374151;font-size:14px;font-weight:700;cursor:pointer;
                           transition:all 0.15s"
                    onmouseover="this.style.borderColor='rgba(130,218,230,0.6)';this.style.color='#0891b2'"
                    onmouseout="this.style.borderColor='#e5e7eb';this.style.color='#374151'">
                ← Danh sách
            </button>
            <button onclick="startExam(selectedGroup, currentPartType)"
                    style="flex:1;padding:12px;border-radius:14px;border:none;cursor:pointer;
                           font-size:14px;font-weight:700;color:#fff;transition:all 0.15s;
                           display:flex;align-items:center;justify-content:center;gap:8px;
                           background:linear-gradient(135deg,${cfg.accent}cc,${cfg.accent});
                           box-shadow:0 4px 12px ${cfg.accent}44">
                <svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"/></svg>
                Làm lại
            </button>
        </div>
    </div>`;
    el.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

function renderExamReviewQuestions(details, cfg) {
    const sourceQuestions = examQuestionSnapshot.length ? examQuestionSnapshot : (selectedGroup?.Questions || []);
    const questionMap = new Map(sourceQuestions.map(q => [String(examObjVal(q, 'Id')), q]));
    return details.map((d, i) => {
        const qId = examObjVal(d, 'Id') || examObjVal(d, 'QuestionId');
        const q = examObjVal(d, 'Question') || questionMap.get(String(qId)) || {};
        const isCorrect = !!examObjVal(d, 'IsCorrect');
        const userAnswer = String(examObjVal(d, 'UserAnswer') || '').trim();
        const correctAnswer = String(examObjVal(d, 'CorrectAnswer') || '').trim();
        const content = examObjVal(q, 'Content') || examObjVal(q, 'QuestionContent') || examObjVal(q, 'QuestionText');
        const statusBg = isCorrect ? '#ecfdf5' : '#fff7ed';
        const statusBorder = isCorrect ? '#a7f3d0' : '#fed7aa';
        const statusText = isCorrect ? '#047857' : '#c2410c';
        return `
        <div style="background:#fff;border:2px solid ${statusBorder};border-radius:16px;overflow:hidden">
            <div style="display:flex;align-items:flex-start;gap:10px;padding:14px 16px;background:${statusBg};border-bottom:1px solid ${statusBorder}">
                <span style="width:30px;height:30px;border-radius:50%;flex-shrink:0;background:#fff;border:2px solid ${statusBorder};display:flex;align-items:center;justify-content:center;font-size:12px;font-weight:900;color:${statusText}">${i + 1}</span>
                <div style="flex:1;min-width:0">
                    <div style="font-size:14px;font-weight:800;color:#111827;line-height:1.55">${content || 'Cau hoi ' + (i + 1)}</div>
                    <div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:8px">
                        <span style="font-size:11px;font-weight:800;color:${statusText};background:#fff;border:1px solid ${statusBorder};border-radius:999px;padding:4px 8px">${isCorrect ? 'Dung' : (userAnswer ? 'Sai' : 'Chua tra loi')}</span>
                        ${!isCorrect ? `<span style="font-size:11px;font-weight:800;color:#047857;background:#ecfdf5;border:1px solid #a7f3d0;border-radius:999px;padding:4px 8px">Dap an: ${correctAnswer}</span>` : ''}
                    </div>
                </div>
            </div>
            <div style="padding:14px 16px">${renderExamReviewBody(q, d, cfg)}</div>
        </div>`;
    }).join('');
}

function renderExamReviewBody(q, d, cfg) {
    const opts = ['A', 'B', 'C', 'D'].filter(k => examOptionText(q, k));
    const qType = String(examObjVal(q, 'QuestionType') || '').toUpperCase();
    const isTF = qType.includes('TRUE');
    const isFill = qType === 'FILL' || qType === 'FILL_IN_BLANK' || (!isTF && opts.length === 0);
    const user = String(examObjVal(d, 'UserAnswer') || '').trim();
    const correct = String(examObjVal(d, 'CorrectAnswer') || '').trim();
    const isCorrect = !!examObjVal(d, 'IsCorrect');

    if (isFill) {
        return `
        <div style="display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:10px">
            <div style="border:2px solid ${isCorrect ? '#a7f3d0' : '#fecaca'};background:${isCorrect ? '#f0fdf4' : '#fff5f5'};border-radius:14px;padding:12px">
                <div style="font-size:11px;font-weight:900;color:${isCorrect ? '#047857' : '#991b1b'};margin-bottom:5px">Cau tra loi cua ban</div>
                <div style="font-size:14px;font-weight:800;color:#111827">${user || '(bo trong)'}</div>
            </div>
            ${!isCorrect ? `<div style="border:2px solid #a7f3d0;background:#f0fdf4;border-radius:14px;padding:12px">
                <div style="font-size:11px;font-weight:900;color:#047857;margin-bottom:5px">Dap an dung</div>
                <div style="font-size:14px;font-weight:800;color:#111827">${correct}</div>
            </div>` : ''}
        </div>`;
    }

    const keys = isTF ? ['True', 'False'] : opts;
    return `<div style="display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));gap:10px">
        ${keys.map(k => renderExamReviewOption(k, isTF ? (k === 'True' ? 'Dung' : 'Sai') : examOptionText(q, k), user, correct, isCorrect, cfg)).join('')}
    </div>`;
}

function renderExamReviewOption(key, text, user, correct, isCorrectAnswer, cfg) {
    const chosen = sameExamAnswer(key, user);
    const correctOpt = sameExamAnswer(key, correct);
    let border = '#e5e7eb', bg = '#fff', color = '#374151', badgeBg = '#f3f4f6', badgeColor = '#6b7280';
    if (correctOpt) {
        border = '#10b981'; bg = '#f0fdf4'; color = '#065f46'; badgeBg = '#d1fae5'; badgeColor = '#047857';
    } else if (chosen && !isCorrectAnswer) {
        border = '#ef4444'; bg = '#fff5f5'; color = '#991b1b'; badgeBg = '#fee2e2'; badgeColor = '#b91c1c';
    }

    return `
    <div style="border:2px solid ${border};background:${bg};border-radius:14px;padding:12px 14px;color:${color}">
        <div style="display:flex;align-items:flex-start;gap:9px">
            <span style="min-width:26px;height:26px;border-radius:9px;display:flex;align-items:center;justify-content:center;background:${badgeBg};color:${badgeColor};font-size:12px;font-weight:900">${key}</span>
            <div style="flex:1;font-size:13px;font-weight:700;line-height:1.45">${text || ''}</div>
            ${correctOpt ? '<span style="width:16px;height:16px;display:flex;align-items:center;justify-content:center;flex-shrink:0"><svg width="13" height="13" fill="none" stroke="#047857" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M5 13l4 4L19 7"/></svg></span>' : ''}
            ${chosen && !correctOpt ? '<span style="width:16px;height:16px;display:flex;align-items:center;justify-content:center;flex-shrink:0"><svg width="12" height="12" fill="none" stroke="#b91c1c" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="3" d="M6 18L18 6M6 6l12 12"/></svg></span>' : ''}
        </div>
        ${chosen ? '<div style="font-size:11px;font-weight:800;margin-top:7px;color:' + color + '">Ban da chon</div>' : ''}
    </div>`;
}

function examObjVal(obj, name) {
    if (!obj) return '';
    const camel = name.charAt(0).toLowerCase() + name.slice(1);
    return obj[name] ?? obj[camel] ?? '';
}

function examOptionText(q, key) {
    return examObjVal(q, 'Option' + key) || examObjVal(q, 'Answer' + key);
}

function sameExamAnswer(a, b) {
    return String(a || '').trim().toLowerCase() === String(b || '').trim().toLowerCase();
}

// ── Mark answers ──────────────────────────────────────────────────────────────
function markAnswers(details) {
    const cfg = TYPE_CONFIG[currentPartType] || TYPE_CONFIG.EXAM;
    details.forEach((d, i) => {
        const qId = d.Id || d.QuestionId;
        const isCorrect = !!d.IsCorrect;

        // Mark option buttons
        document.querySelectorAll(`[data-eid="${qId}"]`).forEach(btn => {
            btn.disabled = true;
            btn.style.cursor = 'default';
            const opt      = btn.getAttribute('data-eopt');
            const isChosen = opt === examAnswers[qId];
            const isCor    = opt === (d.CorrectAnswer || d.correctAnswer);
            if (isCor) {
                btn.style.borderColor = '#10b981';
                btn.style.background  = '#f0fdf4';
                btn.style.color       = '#065f46';
                btn.style.boxShadow   = '0 0 0 3px rgba(16,185,129,0.12)';
            } else if (isChosen) {
                btn.style.borderColor = '#ef4444';
                btn.style.background  = '#fff5f5';
                btn.style.color       = '#991b1b';
                btn.style.boxShadow   = '0 0 0 3px rgba(239,68,68,0.08)';
            }
        });

        // Mark fill input
        const fillEl = document.getElementById('fill-exam-' + qId);
        if (fillEl) {
            fillEl.disabled = true;
            fillEl.style.borderColor = isCorrect ? '#10b981' : '#ef4444';
            if (!isCorrect) {
                const hint = document.createElement('p');
                hint.style.cssText = 'color:#059669;font-size:12px;margin:6px 0 0;font-weight:700;';
                hint.textContent = 'Đáp án: ' + (d.CorrectAnswer || '');
                fillEl.parentElement?.appendChild(hint);
            }
        }

        // Inject result badge + AI button into each question card
        const card = document.getElementById('eq-' + qId);
        if (card) {
            card.style.borderColor = isCorrect ? 'rgba(16,185,129,0.4)' : 'rgba(239,68,68,0.35)';
            card.style.background  = isCorrect ? '#fafffe' : '#fffafa';

            // Remove old injected footer if any
            card.querySelector('.exam-result-footer')?.remove();

            const footer = document.createElement('div');
            footer.className = 'exam-result-footer';
            footer.style.cssText = 'display:flex;align-items:center;justify-content:space-between;margin-top:14px;padding-top:12px;border-top:1.5px solid ' + (isCorrect ? 'rgba(16,185,129,0.2)' : 'rgba(239,68,68,0.15)');

            const badge = document.createElement('span');
            badge.style.cssText = 'font-size:12px;font-weight:800;padding:4px 12px;border-radius:999px;' +
                (isCorrect
                    ? 'background:#d1fae5;color:#047857;border:1px solid #6ee7b7'
                    : 'background:#fee2e2;color:#b91c1c;border:1px solid #fca5a5');
            badge.textContent = isCorrect ? '✓ Đúng' : '✗ Sai — Đáp án: ' + (d.CorrectAnswer || '');

            const aiBtn = document.createElement('button');
            aiBtn.type = 'button';
            aiBtn.dataset.examIdx = String(i);
            aiBtn.style.cssText = 'display:inline-flex;align-items:center;gap:6px;border:1.5px solid #bae6fd;background:#f0f9ff;color:#0369a1;border-radius:8px;padding:6px 12px;font-size:12px;font-weight:700;cursor:pointer;transition:all 0.15s';
            aiBtn.innerHTML = '<svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.663 17h4.673M12 3v1m6.364 1.636l-.707.707M21 12h-1M4 12H3m3.343-5.657l-.707-.707m2.828 9.9a5 5 0 117.072 0l-.548.547A3.374 3.374 0 0014 18.469V19a2 2 0 11-4 0v-.531c0-.895-.356-1.754-.988-2.386l-.548-.547z"/></svg>AI giải thích';
            aiBtn.onmouseover = function() { this.style.background='#e0f2fe'; this.style.borderColor='#38bdf8'; };
            aiBtn.onmouseout  = function() { this.style.background='#f0f9ff'; this.style.borderColor='#bae6fd'; };
            aiBtn.onclick = function() { explainOverviewExamQuestion(parseInt(this.dataset.examIdx), this, true); };

            footer.appendChild(badge);
            footer.appendChild(aiBtn);
            card.appendChild(footer);
        }
    });
}

function getOverviewExamQuestion(index) {
    const detail = examResultDetails[index] || {};
    const qId = examObjVal(detail, 'Id') || examObjVal(detail, 'QuestionId');
    if (qId) {
        const found = examQuestionSnapshot.find(q => String(examObjVal(q, 'Id')) === String(qId));
        if (found) return found;
    }
    return examQuestionSnapshot[index] || {};
}

function getOverviewExamOptions(q) {
    return ['A', 'B', 'C', 'D']
        .filter(k => examOptionText(q, k))
        .map(k => `${k}. ${examOptionText(q, k)}`)
        .join('\n');
}

function escapeOverviewAiHtml(value) {
    return String(value || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function renderOverviewAiLoading(message) {
    return `<div style="display:flex;flex-direction:column;align-items:center;gap:12px;padding:28px 16px">
        <div style="width:44px;height:44px;border:3px solid rgba(130,218,230,0.25);border-top-color:#0ea5e9;border-radius:50%;animation:ov-ai-spin 0.8s linear infinite"></div>
        <div style="font-size:13px;font-weight:700;color:#0369a1">${escapeOverviewAiHtml(message || 'Đang hỏi AI...')}</div>
        <style>@keyframes ov-ai-spin{from{transform:rotate(0)}to{transform:rotate(360deg)}}</style>
    </div>`;
}

// Sanitize: strip markdown bold (**text**), clean up bullets
function cleanOverviewAiText(line) {
    return line
        .replace(/\*\*(.+?)\*\*/g, '$1')   // remove **bold**
        .replace(/\*(.+?)\*/g, '$1')        // remove *italic*
        .replace(/`(.+?)`/g, '$1')          // remove `code`
        .replace(/^#+\s*/, '')              // remove ## headers
        .trim();
}

function renderOverviewAiAnswer(raw) {
    const text = String(raw || '').trim();
    if (!text) return renderOverviewAiLoading('AI chưa trả về nội dung.');

    const lines = text.split(/\r?\n/).map(x => x.trim()).filter(Boolean);
    const sections = [];
    let current = null;

    for (const line of lines) {
        const isHeader = (
            /^#+\s+.{2,}$/.test(line) ||
            (line.endsWith(':') && line.length <= 80 && !line.startsWith('-')) ||
            /^\d+[\.\)]\s*.{4,}$/.test(line)
        );
        const colonMatch = line.match(/^(?:\d+[\.\)]\s*|#+\s*|[-*]\s*)?(.{2,72}?)[：:]\s*(.*)$/);

        if (isHeader || (colonMatch && line.length <= 100)) {
            if (current) sections.push(current);
            const rawTitle = colonMatch ? colonMatch[1] : line;
            const title = cleanOverviewAiText(rawTitle
                .replace(/^\d+[\.\)]\s*/, '')
                .replace(/[：:]$/, ''));
            const rest = colonMatch ? cleanOverviewAiText(colonMatch[2]) : '';
            current = { title, lines: rest ? [rest] : [] };
        } else {
            if (!current) current = { title: 'Giải thích', lines: [] };
            current.lines.push(cleanOverviewAiText(line));
        }
    }
    if (current) sections.push(current);

    // Single-section fallback: render as plain paragraphs
    if (sections.length <= 1) {
        const bodyHtml = (sections[0]?.lines || []).map(l => {
            if (/^[-–•]\s/.test(l))
                return `<div style="display:flex;gap:7px;margin-bottom:5px"><span style="color:#0ea5e9;margin-top:2px;flex-shrink:0">›</span><span>${escapeOverviewAiHtml(l.replace(/^[-–•]\s/, ''))}</span></div>`;
            return `<p style="margin:0 0 6px">${escapeOverviewAiHtml(l)}</p>`;
        }).join('');
        return `<div style="border:1.5px solid #e0f2fe;background:#f0f9ff;border-radius:14px;overflow:hidden">
            <div style="display:flex;align-items:center;gap:8px;padding:11px 14px;background:#e0f2fe">
                <span style="font-size:15px">💡</span>
                <span style="font-size:13px;font-weight:800;color:#0c4a6e">${escapeOverviewAiHtml(sections[0]?.title || 'Giải thích')}</span>
            </div>
            <div style="padding:13px 14px;font-size:14px;line-height:1.75;color:#1e3a5f">${bodyHtml}</div>
        </div>`;
    }

    return sections.map((section, si) => {
        const colors = [
            { border:'#bae6fd', hbg:'#e0f2fe', htxt:'#0c4a6e', icon:'💡' },
            { border:'#a5f3fc', hbg:'#cffafe', htxt:'#164e63', icon:'📖' },
            { border:'#bfdbfe', hbg:'#dbeafe', htxt:'#1e3a8a', icon:'🔍' },
            { border:'#c7d2fe', hbg:'#e0e7ff', htxt:'#312e81', icon:'📌' },
        ];
        const c = colors[si % colors.length];
        const bodyHtml = section.lines.map(l => {
            if (/^[-–•]\s/.test(l))
                return `<div style="display:flex;gap:7px;margin-bottom:5px"><span style="color:#0ea5e9;margin-top:2px;flex-shrink:0">›</span><span>${escapeOverviewAiHtml(l.replace(/^[-–•]\s/, ''))}</span></div>`;
            return `<p style="margin:0 0 6px">${escapeOverviewAiHtml(l)}</p>`;
        }).join('');
        return `<div style="border:1.5px solid ${c.border};background:#fff;border-radius:14px;overflow:hidden">
            <div style="display:flex;align-items:center;gap:8px;padding:11px 14px;background:${c.hbg}">
                <span style="font-size:14px">${c.icon}</span>
                <span style="font-size:13px;font-weight:800;color:${c.htxt}">${escapeOverviewAiHtml(section.title)}</span>
            </div>
            <div style="padding:13px 14px;font-size:14px;line-height:1.75;color:#1e3a5f">${bodyHtml || '<em style="color:#9ca3af">Không có nội dung.</em>'}</div>
        </div>`;
    }).join('<div style="margin:4px 0"></div>');
}

function ensureOverviewAiModal() {
    let modal = document.getElementById('overview-ai-explain-modal');
    if (modal) return modal;

    modal = document.createElement('div');
    modal.id = 'overview-ai-explain-modal';
    modal.style.cssText = 'position:fixed;inset:0;z-index:9999;background:rgba(8,15,40,0.55);backdrop-filter:blur(10px);display:none;align-items:center;justify-content:center;padding:18px';
    modal.onclick = function(e) { if (e.target === modal) closeOverviewAiModal(); };
    modal.innerHTML = `
        <div style="width:min(720px,calc(100vw - 32px));max-height:calc(100vh - 60px);overflow:hidden;background:#fff;border-radius:20px;box-shadow:0 24px 80px rgba(0,0,0,0.25),0 0 0 1px rgba(130,218,230,0.2)">
            <!-- Header -->
            <div style="display:flex;align-items:center;justify-content:space-between;padding:18px 22px;border-bottom:1.5px solid #e0f2fe;background:linear-gradient(135deg,#f0f9ff,#fff)">
                <div style="display:flex;align-items:center;gap:10px">
                    <div style="width:36px;height:36px;border-radius:10px;background:linear-gradient(135deg,#0ea5e9,#0891b2);display:flex;align-items:center;justify-content:center;font-size:16px;box-shadow:0 3px 8px rgba(14,165,233,0.3)">💡</div>
                    <div>
                        <div style="font-size:15px;font-weight:800;color:#0c4a6e">AI Giải thích</div>
                        <div style="font-size:12px;color:#64748b;margin-top:1px">Phân tích câu hỏi và đáp án</div>
                    </div>
                </div>
                <button type="button" onclick="closeOverviewAiModal()"
                        style="width:32px;height:32px;border:1.5px solid #e0f2fe;border-radius:8px;background:#f0f9ff;color:#0369a1;font-size:18px;font-weight:400;cursor:pointer;display:flex;align-items:center;justify-content:center;line-height:1;transition:all 0.15s"
                        onmouseover="this.style.background='#e0f2fe'" onmouseout="this.style.background='#f0f9ff'">×</button>
            </div>
            <!-- Body -->
            <div style="padding:18px 22px 22px;max-height:calc(100vh - 180px);overflow-y:auto;display:flex;flex-direction:column;gap:10px;scrollbar-width:thin;scrollbar-color:#bae6fd transparent">
                <div id="overview-ai-explain-content"></div>
            </div>
        </div>`;
    document.body.appendChild(modal);
    return modal;
}

function closeOverviewAiModal() {
    const modal = document.getElementById('overview-ai-explain-modal');
    if (modal) modal.style.display = 'none';
}

async function explainOverviewExamQuestion(index, btn, revealAnswer) {
    const q = getOverviewExamQuestion(index);
    const d = examResultDetails[index] || {};
    const oldHtml = btn?.innerHTML;
    if (btn) {
        btn.disabled = true;
        btn.innerHTML = 'Đang hỏi AI...';
    }

    const modal = ensureOverviewAiModal();
    modal.style.display = 'flex';
    document.getElementById('overview-ai-explain-content').innerHTML = renderOverviewAiLoading('Đang hỏi AI...');

    try {
        const qId = examObjVal(q, 'Id');
        const userAnswer = revealAnswer
            ? (examObjVal(d, 'UserAnswer') || examAnswers[qId] || '')
            : (examAnswers[qId] || '');
        const correctAnswer = revealAnswer
            ? (examObjVal(d, 'CorrectAnswer') || examObjVal(q, 'CorrectAnswer') || examObjVal(q, 'FillAnswer') || '')
            : '';

        const data = await apiFetch('/api/ai/exercise-help', {
            method: 'POST',
            body: JSON.stringify({
                Mode: currentPartType || 'overview-exam',
                Question: examObjVal(q, 'Content') || examObjVal(q, 'QuestionContent') || examObjVal(q, 'QuestionText'),
                Options: getOverviewExamOptions(q),
                UserAnswer: userAnswer,
                CorrectAnswer: correctAnswer,
                Context: revealAnswer
                    ? 'Hoc vien da nop bai, duoc phep tiet lo va giai thich dap an dung.'
                    : 'Hoc vien dang lam bai, chi goi y cach suy luan; khong tiet lo dap an dung truc tiep.'
            })
        });

        document.getElementById('overview-ai-explain-content').innerHTML =
            renderOverviewAiAnswer(data?.Result || data?.result || 'AI chưa trả về nội dung.');
    } catch (e) {
        document.getElementById('overview-ai-explain-content').innerHTML =
            renderOverviewAiAnswer('Không gọi được AI: ' + (e.message || 'unknown error'));
    } finally {
        if (btn) {
            btn.disabled = false;
            btn.innerHTML = oldHtml || 'AI gợi ý';
        }
    }
}

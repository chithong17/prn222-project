// ══════════════════════════════════════════════════════════════════════════════
// part-speaking.js — Premium light theme + collapsible romaji/meaning
// ══════════════════════════════════════════════════════════════════════════════

const EXAM_TYPE_LABEL = {
    PASSAGE:   'Đoạn văn',
    PICTURE:   'Nhìn tranh',
    QUESTION:  'Câu hỏi tự do',
    MONOLOGUE: 'Độc thoại',
    DIALOGUE:  'Hội thoại'
};
const EXAM_TYPE_ICON = {
    PASSAGE:  `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"/></svg>`,
    PICTURE:  `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>`,
    QUESTION: `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.228 9c.549-1.165 2.03-2 3.772-2 2.21 0 4 1.343 4 3 0 1.4-1.278 2.575-3.006 2.907-.542.104-.994.54-.994 1.093m0 3h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>`,
    MONOLOGUE:`<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8h2a2 2 0 012 2v6a2 2 0 01-2 2h-2v4l-4-4H9a1.994 1.994 0 01-1.414-.586m0 0L11 14h4a2 2 0 002-2V6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2v4l.586-.586z"/></svg>`,
    DIALOGUE: `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"/></svg>`
};
const EXAM_TYPE_STYLE = {
    PASSAGE:  {bg:'rgba(14,165,233,0.06)', border:'rgba(14,165,233,0.25)',  text:'#0891b2', badge:'rgba(14,165,233,0.10)', badgeText:'#0e7490'},
    PICTURE:  {bg:'rgba(124,58,237,0.06)', border:'rgba(124,58,237,0.25)',  text:'#7c3aed', badge:'rgba(124,58,237,0.10)', badgeText:'#6d28d9'},
    QUESTION: {bg:'rgba(217,119,6,0.06)',  border:'rgba(217,119,6,0.25)',   text:'#d97706', badge:'rgba(217,119,6,0.10)',  badgeText:'#b45309'},
    MONOLOGUE:{bg:'rgba(37,99,235,0.06)',  border:'rgba(37,99,235,0.25)',   text:'#2563eb', badge:'rgba(37,99,235,0.10)',  badgeText:'#1d4ed8'},
    DIALOGUE: {bg:'rgba(5,150,105,0.06)',  border:'rgba(5,150,105,0.25)',   text:'#059669', badge:'rgba(5,150,105,0.10)',  badgeText:'#047857'}
};

let _toggleIdx = 0;
function spEsc(s){
    return (s || '')
        .replace(/\\/g, '\\\\')
        .replace(/'/g, "\\'")
        .replace(/\r/g, '')
        .replace(/\n/g, '\\n');
}
function spType(s){ return (s || '').trim().toUpperCase(); }

// ── Collapsible toggle for romaji + meaning ───────────────────────────────────
// Returns HTML for an expandable row. Uses a unique id each time.
function mkToggle(romajiHtml, meaningHtml, accent) {
    if (!romajiHtml && !meaningHtml) return '';
    const id = 'spx-' + (++_toggleIdx);
    return `
    <div style="margin-top:8px">
        <button onclick="(function(b,c){var o=b.getAttribute('data-open')==='1';
            b.setAttribute('data-open',o?'0':'1');
            c.style.display=o?'none':'block';
            b.querySelector('svg').style.transform=o?'rotate(0)':'rotate(90deg)';
        })(this,document.getElementById('${id}'))"
            data-open="0"
            style="display:inline-flex;align-items:center;gap:4px;background:none;border:none;
                   cursor:pointer;font-size:12px;font-weight:700;color:#9ca3af;
                   padding:4px 8px;border-radius:8px;transition:all 0.15s"
            onmouseover="this.style.background='#f3f4f6';this.style.color='#374151'"
            onmouseout="this.style.background='none';this.style.color='#9ca3af'">
            <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"
                 style="transition:transform 0.2s;transform:rotate(0deg)">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M9 5l7 7-7 7"/>
            </svg>
            Romaji &amp; Nghĩa
        </button>
        <div id="${id}" style="display:none;margin-top:6px;padding:10px 14px;
                                background:#f8fafc;border-radius:12px;border:1px solid #e5e7eb">
            ${romajiHtml  ? `<p style="color:#6b7280;font-size:13px;margin:0;line-height:1.6;font-style:italic">${romajiHtml}</p>` : ''}
            ${meaningHtml ? `<p style="color:${accent};font-size:13px;font-weight:700;margin:${romajiHtml?'6px':0} 0 0">${meaningHtml}</p>` : ''}
        </div>
    </div>`;
}

// ── Load speaking exam list ───────────────────────────────────────────────────
async function loadSpeakingList() {
    try {
        const data  = await apiFetch('/api/speaking/exams/' + overviewPartId);
        const exams = data?.Result || [];

        if (!exams.length) {
            showContent(`
                <div style="display:flex;flex-direction:column;align-items:center;padding:80px 24px;
                            background:#fff;border-radius:20px;border:2px solid #e5e7eb;text-align:center">
                    <div style="width:64px;height:64px;border-radius:20px;background:rgba(239,68,68,0.08);border:2px solid rgba(239,68,68,0.2);display:flex;align-items:center;justify-content:center;margin:0 auto 16px">
                        <svg width="28" height="28" fill="none" stroke="#dc2626" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>
                    </div>
                    <div style="font-size:18px;font-weight:800;color:#111827;margin-bottom:8px">${currentPartTitle}</div>
                    <p style="color:#9ca3af;font-size:14px;margin:0">Chưa có bài luyện nói nào.</p>
                </div>`);
            return;
        }

        let html = `
        <div style="background:linear-gradient(135deg,rgba(239,68,68,0.06),rgba(239,68,68,0.02));
                    border:2px solid rgba(239,68,68,0.18);border-radius:20px;padding:22px 26px;
                    margin-bottom:24px;position:relative;overflow:hidden">
            <div style="position:absolute;right:-16px;top:-16px;width:100px;height:100px;
                        border-radius:50%;background:rgba(255,255,255,0.3)"></div>
            <div style="display:flex;align-items:center;gap:16px;position:relative">
                <div style="width:52px;height:52px;border-radius:16px;background:#fff;
                            border:2px solid rgba(239,68,68,0.2);display:flex;align-items:center;
                            justify-content:center;box-shadow:0 2px 8px rgba(0,0,0,0.07)">
                    <svg width="24" height="24" fill="none" stroke="#dc2626" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>
                </div>
                <div>
                    <div style="font-size:11px;font-weight:800;letter-spacing:0.1em;
                                text-transform:uppercase;color:#dc2626;margin-bottom:4px">Luyện nói</div>
                    <div style="font-size:19px;font-weight:900;color:#111827;line-height:1.2">${currentPartTitle}</div>
                    <div style="font-size:13px;color:#6b7280;margin-top:3px">${exams.length} dạng bài · Chọn để bắt đầu</div>
                </div>
            </div>
        </div>
        <div style="display:grid;grid-template-columns:repeat(auto-fill,minmax(270px,1fr));gap:18px">`;

        const partSpeakings = exams.flatMap(ex => ex.Speakings || []);
        exams.forEach((ex, i) => {
            const eType = spType(ex.Type);
            const icon  = EXAM_TYPE_ICON[eType]  || '🎙️';
            const label = EXAM_TYPE_LABEL[eType]  || ex.Type || 'Speaking';
            const sty   = EXAM_TYPE_STYLE[eType]  || EXAM_TYPE_STYLE.PASSAGE;
            const count = partSpeakings.filter(s => spType(s.Type) === eType).length;
            html += `
            <div onclick="startSpeakingExam('${eType}')"
                 style="background:#fff;border:2px solid #e5e7eb;border-radius:20px;padding:20px;
                        cursor:pointer;display:flex;flex-direction:column;gap:14px;
                        box-shadow:0 1px 4px rgba(0,0,0,0.04);transition:all 0.22s;
                        position:relative;overflow:hidden"
                 onmouseover="this.style.borderColor='${sty.border}';this.style.transform='translateY(-4px)';
                              this.style.boxShadow='0 10px 32px ${sty.badge}'"
                 onmouseout="this.style.borderColor='#e5e7eb';this.style.transform='translateY(0)';
                             this.style.boxShadow='0 1px 4px rgba(0,0,0,0.04)'">
                <div style="position:absolute;top:0;left:0;right:0;height:3px;
                            background:linear-gradient(90deg,${sty.text},${sty.border});border-radius:20px 20px 0 0"></div>
                <div style="display:flex;align-items:flex-start;justify-content:space-between;margin-top:4px">
                    <div style="width:48px;height:48px;border-radius:14px;font-size:22px;
                                display:flex;align-items:center;justify-content:center;
                                background:${sty.badge};border:1.5px solid ${sty.border}">${icon}</div>
                    <span style="font-size:11px;font-weight:800;padding:3px 9px;border-radius:999px;
                                 background:${sty.badge};color:${sty.badgeText}">${label}</span>
                </div>
                <div>
                    <div style="font-size:15px;font-weight:900;color:#111827;line-height:1.3;margin-bottom:5px">
                        ${ex.Title || 'Bài luyện nói ' + (i+1)}
                    </div>
                    <div style="font-size:13px;color:#6b7280">${count} phần luyện tập</div>
                </div>
                <div style="display:flex;align-items:center;justify-content:space-between;
                            padding-top:10px;border-top:1.5px solid #f3f4f6;margin-top:auto">
                    <span style="font-size:12px;color:#9ca3af">Nhấn để bắt đầu</span>
                    <span style="font-size:13px;font-weight:800;color:${sty.text};
                                 display:flex;align-items:center;gap:3px">
                        Luyện ngay
                        <svg width="14" height="14" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M9 5l7 7-7 7"/>
                        </svg>
                    </span>
                </div>
            </div>`;
        });
        html += `</div>`;
        showContent(html);
    } catch(e){ showError('Lỗi: ' + e.message); }
}

// ── Start speaking exam ───────────────────────────────────────────────────────
async function startSpeakingExam(examType) {
    examType = spType(examType);
    const sty = EXAM_TYPE_STYLE[examType] || EXAM_TYPE_STYLE.PASSAGE;
    switchToDetail(spBackBtn() + spLoadingBox());
    try {
        const data = await apiFetch('/api/speaking/overview/' + overviewPartId + '/type/' + encodeURIComponent(examType));
        const speakings = data?.Result || [];
        if (!speakings.length) {
            document.getElementById('main-detail').innerHTML = spBackBtn() + spEmptyBox('Chưa có nội dung.');
            return;
        }
        renderSpeakingContent(speakings, overviewPartId, examType);
    } catch(e) {
        document.getElementById('main-detail').innerHTML = spBackBtn() + spErrBox('Lỗi: ' + e.message);
    }
}

function spBackBtn() {
    return `<button onclick="backToList()"
        style="display:inline-flex;align-items:center;gap:6px;color:#6b7280;font-size:14px;
               font-weight:600;background:none;border:none;cursor:pointer;margin-bottom:22px;
               padding:8px 12px;border-radius:12px"
        onmouseover="this.style.background='#f0f9ff';this.style.color='#0891b2'"
        onmouseout="this.style.background='none';this.style.color='#6b7280'">
        <svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7"/>
        </svg>Quay lại danh sách</button>`;
}
function spLoadingBox() {
    return `<div style="display:flex;flex-direction:column;align-items:center;padding:80px 24px;
                        background:#fff;border-radius:20px;border:2px solid #e5e7eb">
        <div style="width:38px;height:38px;border:3px solid #e5e7eb;border-top-color:#0891b2;
                    border-radius:50%;animation:spin .7s linear infinite;margin-bottom:14px"></div>
        <p style="color:#9ca3af;font-size:14px;font-weight:500;margin:0">Đang tải...</p>
    </div>`;
}
function spEmptyBox(msg) {
    return `<div style="display:flex;flex-direction:column;align-items:center;padding:60px 24px;
                        background:#fff;border-radius:20px;border:2px solid #e5e7eb;text-align:center">
        <div style="width:52px;height:52px;border-radius:16px;background:rgba(239,68,68,0.08);border:2px solid rgba(239,68,68,0.2);display:flex;align-items:center;justify-content:center;margin:0 auto 12px">
            <svg width="24" height="24" fill="none" stroke="#9ca3af" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 13V6a2 2 0 00-2-2H6a2 2 0 00-2 2v7m16 0v5a2 2 0 01-2 2H6a2 2 0 01-2-2v-5m16 0h-2.586a1 1 0 00-.707.293l-2.414 2.414a1 1 0 01-.707.293h-3.172a1 1 0 01-.707-.293l-2.414-2.414A1 1 0 006.586 13H4"/></svg>
        </div>
        <p style="color:#9ca3af;font-size:14px;margin:0">${msg}</p>
    </div>`;
}
function spErrBox(msg) {
    return `<div style="padding:18px 22px;background:#fff5f5;border-radius:14px;
                        border:2px solid #fca5a5;color:#dc2626;font-size:14px;font-weight:600">${msg}</div>`;
}

// ── Render detail ─────────────────────────────────────────────────────────────
function renderSpeakingContent(speakings, examId, examType) {
    examType = spType(examType);
    const icon  = EXAM_TYPE_ICON[examType]  || '🎙️';
    const label = EXAM_TYPE_LABEL[examType] || 'Luyện nói';
    const sty   = EXAM_TYPE_STYLE[examType] || EXAM_TYPE_STYLE.PASSAGE;

    let bodyHtml = '';
    if      (examType==='PASSAGE')  bodyHtml = spRenderPassage(speakings, sty);
    else if (examType==='PICTURE')  bodyHtml = spRenderPicture(speakings, sty);
    else if (examType==='QUESTION') bodyHtml = spRenderQuestion(speakings, sty);
    else bodyHtml = speakings.map((sp,si) => spRenderGeneric(sp,si,sty)).join('');

    document.getElementById('main-detail').innerHTML = spBackBtn() + `
    <!-- Section header -->
    <div style="background:linear-gradient(135deg,${sty.bg},rgba(255,255,255,0.95));
                border:2px solid ${sty.border};border-radius:20px;padding:20px 24px;
                margin-bottom:22px;position:relative;overflow:hidden">
        <div style="position:absolute;right:-14px;top:-14px;width:90px;height:90px;
                    border-radius:50%;background:rgba(255,255,255,0.4)"></div>
        <div style="display:flex;align-items:center;gap:14px;position:relative">
            <div style="width:52px;height:52px;border-radius:16px;background:#fff;
                        border:2px solid ${sty.border};display:flex;align-items:center;
                        justify-content:center;font-size:26px;box-shadow:0 2px 6px rgba(0,0,0,0.06)">${icon}</div>
            <div>
                <div style="font-size:11px;font-weight:800;letter-spacing:0.1em;
                            text-transform:uppercase;color:${sty.text};margin-bottom:3px">${label}</div>
                <div style="font-size:18px;font-weight:900;color:#111827">${label}</div>
                <div style="font-size:13px;color:#6b7280;margin-top:2px">${speakings.length} phần · Ghi âm và xem đáp án mẫu</div>
            </div>
        </div>
    </div>
    ${bodyHtml}`;
}

// ── Card wrapper ──────────────────────────────────────────────────────────────
function spCard(headerHtml, bodyHtml) {
    return `<div style="background:#fff;border:2px solid #e8ecf0;border-radius:20px;
                        overflow:hidden;margin-bottom:18px;
                        box-shadow:0 2px 10px rgba(0,0,0,0.04);
                        transition:box-shadow 0.2s,border-color 0.2s"
                 onmouseover="this.style.boxShadow='0 6px 20px rgba(0,0,0,0.08)';this.style.borderColor='#cbd5e1'"
                 onmouseout="this.style.boxShadow='0 2px 10px rgba(0,0,0,0.04)';this.style.borderColor='#e8ecf0'">
        ${headerHtml}
        <div style="padding:20px 22px">${bodyHtml}</div>
    </div>`;
}

function spCardHeader(icon, title, subtitle, badge, sty) {
    return `<div style="display:flex;align-items:center;gap:12px;padding:16px 22px;
                        background:${sty.bg};border-bottom:2px solid #f0f4f8">
        <div style="width:42px;height:42px;border-radius:13px;background:#fff;
                    border:1.5px solid ${sty.border};display:flex;align-items:center;
                    justify-content:center;font-size:20px;flex-shrink:0">${icon}</div>
        <div style="flex:1;min-width:0">
            <div style="font-size:14px;font-weight:900;color:#111827;
                        white-space:nowrap;overflow:hidden;text-overflow:ellipsis">${title}</div>
            ${subtitle ? `<div style="font-size:12px;color:#6b7280;margin-top:2px">${subtitle}</div>` : ''}
        </div>
        <span style="font-size:11px;font-weight:800;padding:3px 9px;border-radius:999px;
                     flex-shrink:0;background:#fff;color:${sty.text};border:1.5px solid ${sty.border}">${badge}</span>
    </div>`;
}

function spSectionLabel(text, sty) {
    return `<div style="display:flex;align-items:center;gap:8px;margin-bottom:12px">
        <div style="width:3px;height:14px;border-radius:3px;background:${sty.text}"></div>
        <span style="font-size:11px;font-weight:800;letter-spacing:0.1em;
                     text-transform:uppercase;color:${sty.text}">${text}</span>
    </div>`;
}

// ── Passage ───────────────────────────────────────────────────────────────────
function spRenderPassage(speakings, sty) {
    return speakings.map((sp, si) => {
        const header = spCardHeader('📖', sp.Topic||'Phần '+(si+1), sp.Description||'', 'Đoạn văn', sty);
        const body = `
            ${sp.Passage ? `
            <div style="margin-bottom:18px">
                ${spSectionLabel('Đọc đoạn văn', sty)}
                <div style="background:#f8fbff;border:1.5px solid ${sty.border};border-radius:14px;
                            padding:16px 20px">
                    <p style="color:#111827;font-size:17px;line-height:1.85;font-weight:600;margin:0">${sp.Passage}</p>
                    ${mkToggle(sp.PassageRomaji, sp.PassageMeaning, sty.text)}
                </div>
                <div style="display:flex;align-items:center;gap:10px;margin-top:12px">
                    <button onclick="speak('${spEsc(sp.Passage)}','ja-JP')"
                            style="display:inline-flex;align-items:center;gap:6px;padding:7px 14px;
                                   border-radius:10px;border:1.5px solid ${sty.border};background:${sty.bg};
                                   color:${sty.text};font-size:13px;font-weight:700;cursor:pointer">
                        <svg width="14" height="14" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5L6 9H2v6h4l5 4V5zM19.07 4.93a10 10 0 010 14.14M15.54 8.46a5 5 0 010 7.07"/></svg> Nghe mẫu
                    </button>
                    <div id="rec-psg-${sp.Id}"
                         onclick="toggleRecord('rec-psg-${sp.Id}','stat-psg-${sp.Id}','${spEsc(sp.Passage)}','res-psg-${sp.Id}',true)"
                         style="width:40px;height:40px;border-radius:50%;background:#fff5f5;
                                border:2px solid #fca5a5;display:flex;align-items:center;
                                justify-content:center;font-size:18px;cursor:pointer;
                                box-shadow:0 2px 6px rgba(239,68,68,0.1);transition:all 0.2s"
                         onmouseover="this.style.background='#fee2e2';this.style.transform='scale(1.08)'"
                         onmouseout="this.style.background='#fff5f5';this.style.transform='scale(1)'">🎤</div>
                    <span id="stat-psg-${sp.Id}" style="color:#9ca3af;font-size:12px;font-weight:500">Nhấn để ghi âm</span>
                </div>
                <div id="res-psg-${sp.Id}" style="display:none;margin-top:10px"></div>
            </div>` : ''}
            ${spRenderQs(sp.SpeakingQuestions||[], sty)}`;
        return spCard(header, body);
    }).join('');
}

// ── Picture ───────────────────────────────────────────────────────────────────
function spRenderPicture(speakings, sty) {
    return speakings.map((sp, si) => {
        const header = spCardHeader('🖼️', sp.Topic||'Phần '+(si+1), sp.Description||'', 'Nhìn tranh', sty);
        const body = `
            <div style="margin-bottom:18px">
                ${spSectionLabel('Quan sát và mô tả', sty)}
                ${sp.ImgUrl
                    ? `<div style="border-radius:14px;overflow:hidden;border:1.5px solid ${sty.border}">
                           <img src="${sp.ImgUrl}" alt="Hình ảnh" style="width:100%;max-height:260px;object-fit:cover;display:block"/></div>`
                    : `<div style="border:2px dashed #d1d5db;border-radius:14px;height:140px;display:flex;
                                   flex-direction:column;align-items:center;justify-content:center;background:#f9fafb">
                           <div style="font-size:36px;margin-bottom:8px">🖼️</div>
                           <p style="color:#9ca3af;font-size:13px;margin:0">Chưa có hình ảnh</p></div>`}
                ${sp.Passage ? `
                <div style="margin-top:12px;background:${sty.bg};border:1.5px solid ${sty.border};
                            border-radius:12px;padding:12px 16px">
                    <p style="font-size:11px;font-weight:800;color:${sty.text};margin:0 0 6px;
                               text-transform:uppercase;letter-spacing:0.08em;display:flex;align-items:center;gap:5px">
                        <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
                        Gợi ý mô tả
                    </p>
                    <p style="color:#111827;font-size:14px;font-weight:600;margin:0;line-height:1.6">${sp.Passage}</p>
                    ${mkToggle(sp.PassageRomaji, sp.PassageMeaning, sty.text)}
                </div>` : ''}
            </div>
            ${spRenderQs(sp.SpeakingQuestions||[], sty)}`;
        return spCard(header, body);
    }).join('');
}

// ── Question ──────────────────────────────────────────────────────────────────
function spRenderQuestion(speakings, sty) {
    return speakings.map((sp, si) => {
        const header = spCardHeader('❓', sp.Topic||'Phần '+(si+1), sp.Description||'', 'Câu hỏi tự do', sty);
        const body = `
            ${sp.Passage ? `
            <div style="margin-bottom:18px">
                ${spSectionLabel('Tình huống / Đề bài', sty)}
                <div style="background:${sty.bg};border:1.5px solid ${sty.border};border-radius:12px;padding:14px 18px">
                    <p style="color:#111827;font-size:15px;font-weight:600;line-height:1.7;margin:0">${sp.Passage}</p>
                    ${mkToggle(sp.PassageRomaji, sp.PassageMeaning, sty.text)}
                </div>
            </div>` : ''}
            ${spRenderQs(sp.SpeakingQuestions||[], sty)}`;
        return spCard(header, body);
    }).join('');
}

// ── Generic ───────────────────────────────────────────────────────────────────
function spRenderGeneric(sp, si, sty) {
    sty = sty || EXAM_TYPE_STYLE.PASSAGE;
    const header = spCardHeader('🎙️', sp.Topic||'Phần '+(si+1), sp.Description||'', 'Speaking', sty);
    const body = `
        ${sp.Passage ? `
        <div style="background:#f8fbff;border:1.5px solid ${sty.border};border-radius:14px;
                    padding:16px 20px;margin-bottom:14px">
            <p style="color:#111827;font-size:16px;line-height:1.8;font-weight:600;margin:0">${sp.Passage}</p>
            ${mkToggle(sp.PassageRomaji, sp.PassageMeaning, sty.text)}
        </div>` : ''}
        ${spRenderQs(sp.SpeakingQuestions||[], sty)}`;
    return spCard(header, body);
}

// ── Question list ─────────────────────────────────────────────────────────────
function spRenderQs(questions, sty) {
    sty = sty || EXAM_TYPE_STYLE.PASSAGE;
    if (!questions.length) return `
        <div style="display:flex;align-items:center;gap:10px;padding:12px;color:#9ca3af">
            <svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"/></svg>
            <p style="font-size:13px;font-style:italic;margin:0">Chưa có câu hỏi cho phần này.</p>
        </div>`;

    return `
    ${spSectionLabel('Câu hỏi luyện tập', sty)}
    <div style="display:flex;flex-direction:column;gap:12px">
        ${questions.map((q, qi) => `
        <div style="background:#f9fafb;border:1.5px solid #e5e7eb;border-radius:16px;padding:16px;
                    transition:all 0.18s"
             onmouseover="this.style.background='#fff';this.style.borderColor='${sty.border}';
                          this.style.boxShadow='0 2px 8px rgba(0,0,0,0.06)'"
             onmouseout="this.style.background='#f9fafb';this.style.borderColor='#e5e7eb';
                         this.style.boxShadow='none'">
            <!-- Q text row -->
            <div style="display:flex;align-items:flex-start;gap:10px;margin-bottom:10px">
                <span style="width:26px;height:26px;border-radius:50%;flex-shrink:0;
                             background:${sty.badge};color:${sty.badgeText};border:1.5px solid ${sty.border};
                             display:flex;align-items:center;justify-content:center;
                             font-size:12px;font-weight:900;margin-top:1px">${qi+1}</span>
                <div style="flex:1;min-width:0">
                    <p style="color:#111827;font-size:14px;font-weight:700;line-height:1.6;margin:0">${q.Question||''}</p>
                    ${mkToggle(q.QuestionRomaji, q.QuestionMeaning, sty.text)}
                </div>
                <button onclick="speak('${spEsc(q.Question)}','ja-JP')"
                        style="width:32px;height:32px;border-radius:9px;flex-shrink:0;
                               border:1.5px solid ${sty.border};background:${sty.badge};
                               color:${sty.text};cursor:pointer;
                               display:flex;align-items:center;justify-content:center;
                               transition:all 0.15s"
                        onmouseover="this.style.transform='scale(1.1)'"
                        onmouseout="this.style.transform='scale(1)'">
                    <svg width="14" height="14" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5L6 9H2v6h4l5 4V5zM19.07 4.93a10 10 0 010 14.14M15.54 8.46a5 5 0 010 7.07"/></svg>
                </button>
            </div>

            <!-- Answer accordion -->
            ${q.Answer ? `
            <div style="margin-bottom:10px;border-radius:10px;overflow:hidden;border:1.5px solid #e5e7eb">
                <button onclick="(function(b,c){var o=b.getAttribute('data-open')==='1';
                    b.setAttribute('data-open',o?'0':'1');
                    c.style.display=o?'none':'block';
                    b.querySelector('.arr').style.transform=o?'rotate(0)':'rotate(90deg)';
                })(this,this.nextElementSibling)"
                        data-open="0"
                        style="width:100%;display:flex;align-items:center;justify-content:space-between;
                               padding:9px 12px;background:#f3f4f6;border:none;cursor:pointer;
                               font-size:13px;font-weight:700;color:#374151;transition:background 0.15s"
                        onmouseover="this.style.background='#e9ecef'"
                        onmouseout="this.style.background='#f3f4f6'">
                    <span style="display:flex;align-items:center;gap:6px">
                        <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
                        Xem đáp án mẫu
                    </span>
                    <svg class="arr" width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"
                         style="transition:transform 0.2s;transform:rotate(0deg);color:#6b7280;flex-shrink:0">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M9 5l7 7-7 7"/>
                    </svg>
                </button>
                <div style="display:none;padding:12px 14px;background:#fff">
                    <p style="color:#111827;font-size:14px;font-weight:600;margin:0;line-height:1.6">${q.Answer}</p>
                    ${mkToggle(q.AnswerRomaji, q.AnswerMeaning, sty.text)}
                </div>
            </div>` : ''}

            <!-- Record -->
            <div style="display:flex;align-items:center;gap:10px;padding-top:10px;
                        border-top:1.5px solid #f0f0f0">
                <div id="rec-q-${q.Id}"
                     onclick="toggleRecord('rec-q-${q.Id}','stat-q-${q.Id}','${spEsc(q.Question)}','res-q-${q.Id}',false,'${spEsc(q.Answer || '')}')"
                     style="width:38px;height:38px;border-radius:50%;background:#fff5f5;
                            border:2px solid #fca5a5;display:flex;align-items:center;
                            justify-content:center;font-size:17px;cursor:pointer;
                            box-shadow:0 1px 4px rgba(239,68,68,0.1);transition:all 0.2s;flex-shrink:0"
                     onmouseover="this.style.background='#fee2e2';this.style.transform='scale(1.08)'"
                     onmouseout="this.style.background='#fff5f5';this.style.transform='scale(1)'">🎤</div>
                <span id="stat-q-${q.Id}" style="color:#9ca3af;font-size:12px;font-weight:500">
                    Nhấn để ghi âm câu trả lời
                </span>
            </div>
            <div id="res-q-${q.Id}" style="display:none;margin-top:10px"></div>
        </div>`).join('')}
    </div>`;
}

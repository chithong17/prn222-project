// speaking-practice.js
// Handles the Speaking section in Overview Part page

(function () {
    'use strict';

    // ── Label maps ────────────────────────────────────────────────
    const EXAM_TYPE_LABEL = {
        PASSAGE:  'Đoạn văn',
        PICTURE:  'Nhìn tranh',
        QUESTION: 'Câu hỏi tự do',
        MONOLOGUE:'Độc thoại',
        DIALOGUE: 'Hội thoại',
    };
    const EXAM_TYPE_ICON = {
        PASSAGE:  `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"/></svg>`,
        PICTURE:  `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>`,
        QUESTION: `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.228 9c.549-1.165 2.03-2 3.772-2 2.21 0 4 1.343 4 3 0 1.4-1.278 2.575-3.006 2.907-.542.104-.994.54-.994 1.093m0 3h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>`,
        MONOLOGUE:`<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 8h2a2 2 0 012 2v6a2 2 0 01-2 2h-2v4l-4-4H9a1.994 1.994 0 01-1.414-.586m0 0L11 14h4a2 2 0 002-2V6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2v4l.586-.586z"/></svg>`,
        DIALOGUE: `<svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"/></svg>`,
    };
    const EXAM_TYPE_COLOR = {
        PASSAGE:  'bg-indigo-600/20 text-indigo-300',
        PICTURE:  'bg-purple-600/20 text-purple-300',
        QUESTION: 'bg-orange-600/20 text-orange-300',
        MONOLOGUE:'bg-blue-600/20 text-blue-300',
        DIALOGUE: 'bg-green-600/20 text-green-300',
    };

    // ── Escape helper ─────────────────────────────────────────────
    function esc(s) {
        return (s || '')
            .replace(/\\/g, '\\\\')
            .replace(/'/g, "\\'")
            .replace(/\r/g, '')
            .replace(/\n/g, '\\n');
    }

    // ── Load exam list ────────────────────────────────────────────
    window.loadSpeakingList = async function () {
        try {
            const data  = await apiFetch('/api/speaking/exams/' + overviewPartId);
            const exams = data?.Result || [];

            if (!exams.length) {
                showContent(`<div class="text-center py-20">
                    <div class="flex justify-center mb-4">
                        <div class="w-16 h-16 rounded-2xl bg-red-600/20 border border-red-700/30 flex items-center justify-center">
                            <svg width="32" height="32" fill="none" stroke="#dc2626" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>
                        </div>
                    </div>
                    <h3 class="text-xl font-semibold text-white mb-2">${currentPartTitle}</h3>
                    <p class="text-gray-500">Chưa có bài luyện nói nào.</p></div>`);
                return;
            }

            const html = `
            <div class="bg-gradient-to-r from-red-950/40 to-gray-900 border border-red-700/30 rounded-2xl p-6 mb-6">
                <div class="flex items-center gap-3">
                    <div class="w-12 h-12 rounded-xl bg-red-600/20 border border-red-700/30 flex items-center justify-content:center flex items-center justify-center">
                        <svg width="24" height="24" fill="none" stroke="#ef4444" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>
                    </div>
                    <div>
                        <h1 class="text-2xl font-bold text-white">${currentPartTitle}</h1>
                        <p class="text-gray-400 text-sm mt-1">${exams.length} bài luyện nói · Nhấn để bắt đầu luyện tập</p>
                    </div>
                </div>
            </div>
            <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
                ${exams.map((ex, i) => {
                    const eType  = (ex.Type || '').toUpperCase();
                    const icon   = EXAM_TYPE_ICON[eType]  || '🎙️';
                    const label  = EXAM_TYPE_LABEL[eType] || ex.Type || 'Speaking';
                    const color  = EXAM_TYPE_COLOR[eType] || 'bg-red-600/20 text-red-300';
                    return `
                    <div class="group-card" onclick="startSpeakingExam(${ex.Id}, '${eType}')">
                        <div class="flex items-start justify-between">
                            <span class="text-3xl">${icon}</span>
                            <span class="text-xs ${color} px-2 py-0.5 rounded-full">${label}</span>
                        </div>
                        <div>
                            <h3 class="font-bold text-white text-lg">${ex.Title || 'Bài luyện nói ' + (i + 1)}</h3>
                            <p class="text-gray-400 text-sm mt-1">${(ex.Speakings || []).length} phần luyện tập</p>
                        </div>
                        <div class="text-red-400 text-sm font-semibold">Bắt đầu luyện →</div>
                    </div>`;
                }).join('')}
            </div>`;
            showContent(html);
        } catch (e) { showError('Lỗi: ' + e.message); }
    };

    // ── Start a specific exam ─────────────────────────────────────
    window.startSpeakingExam = async function (examId, examType) {
        examType = (examType || '').toUpperCase();

        switchToDetail(`
            <button onclick="backToList()" class="flex items-center gap-2 text-gray-400 hover:text-white text-sm mb-5 transition-colors">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7"/>
                </svg>
                Quay lại danh sách
            </button>
            <div class="text-center py-12">
                <div class="w-8 h-8 border-2 border-red-500 border-t-transparent rounded-full animate-spin mx-auto mb-3"></div>
                <p class="text-gray-400">Đang tải...</p>
            </div>`);

        try {
            const data     = await apiFetch('/api/speaking/' + examId);
            const speakings = data?.Result || [];

            if (!speakings.length) {
                document.getElementById('main-detail').innerHTML +=
                    `<p class="text-center text-gray-500 mt-4">Chưa có nội dung.</p>`;
                return;
            }
            renderSpeakingContent(speakings, examId, examType);
        } catch (e) {
            document.getElementById('main-detail').innerHTML +=
                `<p class="text-center text-red-400 mt-4">Lỗi: ${e.message}</p>`;
        }
    };

    // ── Render speaking content (filtered by examType) ─────────────
    window.renderSpeakingContent = function (speakings, examId, examType) {
        examType = (examType || '').toUpperCase();

        const icon  = EXAM_TYPE_ICON[examType]  || '🎙️';
        const label = EXAM_TYPE_LABEL[examType] || 'Luyện nói';
        const color = EXAM_TYPE_COLOR[examType] || 'bg-red-600/20 text-red-300';

        let html = '';
        if (examType === 'PASSAGE') {
            html = renderPassageExam(speakings);
        } else if (examType === 'PICTURE') {
            html = renderPictureExam(speakings);
        } else if (examType === 'QUESTION') {
            html = renderQuestionExam(speakings);
        } else {
            // Fallback: render all speaking items generically
            html = speakings.map((sp, si) => renderGenericSpeaking(sp, si)).join('');
        }

        document.getElementById('main-detail').innerHTML = `
            <button onclick="backToList()" class="flex items-center gap-2 text-gray-400 hover:text-white text-sm mb-5 transition-colors">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7"/>
                </svg>
                Quay lại danh sách
            </button>
            <div class="bg-gradient-to-r from-red-950/40 to-gray-900 border border-red-700/30 rounded-2xl p-5 mb-6">
                <div class="flex items-center gap-3">
                    <span class="text-3xl">${icon}</span>
                    <div>
                        <h2 class="text-xl font-bold text-white">${label}</h2>
                        <p class="text-gray-400 text-sm">${speakings.length} phần · Ghi âm câu trả lời và xem đáp án mẫu</p>
                    </div>
                </div>
            </div>
            ${html}`;
    };

    // ── PASSAGE renderer ──────────────────────────────────────────
    function renderPassageExam(speakings) {
        return speakings.map((sp, si) => `
        <div class="bg-gray-900/60 border border-gray-800 rounded-2xl overflow-hidden mb-5">
            <div class="flex items-center gap-3 p-5 border-b border-gray-800">
                <div class="w-10 h-10 rounded-xl bg-indigo-600/20 flex items-center justify-center">
                    <svg width="18" height="18" fill="none" stroke="#818cf8" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"/></svg>
                </div>
                <div class="flex-1">
                    <h3 class="font-bold text-white">${sp.Topic || 'Phần ' + (si + 1)}</h3>
                    ${sp.Description ? `<p class="text-gray-400 text-sm mt-0.5">${sp.Description}</p>` : ''}
                </div>
                <span class="text-xs bg-indigo-600/20 text-indigo-300 px-2 py-0.5 rounded-full">Đoạn văn</span>
            </div>
            <div class="p-5 space-y-4">
                ${sp.Passage ? `
                <div>
                    <div class="flex items-center gap-2 text-xs font-semibold text-indigo-400 uppercase tracking-wider mb-3">
                        <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.746 0 3.332.477 4.5 1.253v13C19.832 18.477 18.246 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"/></svg>
                        Đọc đoạn văn
                    </div>
                    <div class="passage-box">
                        <p class="text-white jp-text text-lg leading-loose">${sp.Passage}</p>
                        ${sp.PassageRomaji  ? `<p class="text-gray-500 text-sm mt-2 leading-loose">${sp.PassageRomaji}</p>`  : ''}
                        ${sp.PassageMeaning ? `<p class="text-indigo-300 text-sm mt-2">${sp.PassageMeaning}</p>` : ''}
                    </div>
                    <div class="flex items-center gap-3 mt-3">
                        <button onclick="speak('${esc(sp.Passage)}', 'ja-JP')"
                                class="flex items-center gap-2 text-indigo-400 border border-indigo-500/30 hover:bg-indigo-500/10 px-4 py-2 rounded-xl text-sm transition-all">
                            <svg width="14" height="14" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5L6 9H2v6h4l5 4V5zM19.07 4.93a10 10 0 010 14.14M15.54 8.46a5 5 0 010 7.07"/></svg>
                            Nghe mẫu
                        </button>
                        <div class="rec-btn" id="rec-psg-${sp.Id}"
                             onclick="toggleRecord('rec-psg-${sp.Id}','stat-psg-${sp.Id}','${esc(sp.Passage)}','res-psg-${sp.Id}', true)">🎤</div>
                        <span class="text-gray-500 text-xs" id="stat-psg-${sp.Id}">Nhấn để ghi âm đoạn văn</span>
                    </div>
                    <div id="res-psg-${sp.Id}" class="hidden mt-2"></div>
                </div>` : ''}
                ${renderQuestions(sp.SpeakingQuestions || [], 'indigo')}
            </div>
        </div>`).join('');
    }

    // ── PICTURE renderer ──────────────────────────────────────────
    function renderPictureExam(speakings) {
        return speakings.map((sp, si) => `
        <div class="bg-gray-900/60 border border-gray-800 rounded-2xl overflow-hidden mb-5">
            <div class="flex items-center gap-3 p-5 border-b border-gray-800">
                <div class="w-10 h-10 rounded-xl bg-purple-600/20 flex items-center justify-center">
                    <svg width="18" height="18" fill="none" stroke="#c084fc" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>
                </div>
                <div class="flex-1">
                    <h3 class="font-bold text-white">${sp.Topic || 'Phần ' + (si + 1)}</h3>
                    ${sp.Description ? `<p class="text-gray-400 text-sm mt-0.5">${sp.Description}</p>` : ''}
                </div>
                <span class="text-xs bg-purple-600/20 text-purple-300 px-2 py-0.5 rounded-full">Nhìn tranh</span>
            </div>
            <div class="p-5 space-y-4">
                <div class="flex items-center gap-2 text-xs font-semibold text-purple-400 uppercase tracking-wider mb-3">
                    <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>
                    Quan sát và mô tả
                </div>
                ${sp.ImgUrl ? `
                <div class="rounded-2xl overflow-hidden border border-purple-700/30 mb-4">
                    <img src="${sp.ImgUrl}" alt="Hình ảnh luyện nói" class="w-full max-h-80 object-cover"/>
                </div>` : `
                <div class="bg-gray-800/50 border-2 border-dashed border-gray-700 rounded-2xl flex items-center justify-center h-48 mb-4">
                    <div class="text-center text-gray-600">
                        <div class="flex justify-center mb-2">
                            <svg width="40" height="40" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"/></svg>
                        </div>
                        <p class="text-sm">Chưa có hình ảnh</p>
                    </div>
                </div>`}
                ${sp.Passage ? `
                <div class="bg-purple-900/10 border border-purple-700/20 rounded-xl p-4">
                    <p class="text-xs text-purple-400 font-semibold flex items-center gap-1 mb-2">
                        <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
                        Gợi ý mô tả:
                    </p>
                    <p class="text-white jp-text">${sp.Passage}</p>
                    ${sp.PassageMeaning ? `<p class="text-purple-300 text-sm mt-1">${sp.PassageMeaning}</p>` : ''}
                </div>` : ''}
                ${renderQuestions(sp.SpeakingQuestions || [], 'purple')}
            </div>
        </div>`).join('');
    }

    // ── QUESTION renderer ─────────────────────────────────────────
    function renderQuestionExam(speakings) {
        return speakings.map((sp, si) => `
        <div class="bg-gray-900/60 border border-gray-800 rounded-2xl overflow-hidden mb-5">
            <div class="flex items-center gap-3 p-5 border-b border-gray-800">
                <div class="w-10 h-10 rounded-xl bg-orange-600/20 flex items-center justify-center">
                    <svg width="18" height="18" fill="none" stroke="#fb923c" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.228 9c.549-1.165 2.03-2 3.772-2 2.21 0 4 1.343 4 3 0 1.4-1.278 2.575-3.006 2.907-.542.104-.994.54-.994 1.093m0 3h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>
                </div>
                <div class="flex-1">
                    <h3 class="font-bold text-white">${sp.Topic || 'Phần ' + (si + 1)}</h3>
                    ${sp.Description ? `<p class="text-gray-400 text-sm mt-0.5">${sp.Description}</p>` : ''}
                </div>
                <span class="text-xs bg-orange-600/20 text-orange-300 px-2 py-0.5 rounded-full">Câu hỏi tự do</span>
            </div>
            <div class="p-5 space-y-4">
                <div class="flex items-center gap-2 text-xs font-semibold text-orange-400 uppercase tracking-wider mb-3">
                    <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.228 9c.549-1.165 2.03-2 3.772-2 2.21 0 4 1.343 4 3 0 1.4-1.278 2.575-3.006 2.907-.542.104-.994.54-.994 1.093m0 3h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>
                    Trả lời câu hỏi
                </div>
                ${sp.Passage ? `
                <div class="bg-orange-900/10 border border-orange-700/30 rounded-xl p-4 mb-2">
                    <p class="text-xs text-orange-400 font-semibold flex items-center gap-1 mb-2">
                        <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
                        Tình huống / Đề bài:
                    </p>
                    <p class="text-white jp-text leading-relaxed">${sp.Passage}</p>
                    ${sp.PassageMeaning ? `<p class="text-orange-300 text-sm mt-2">${sp.PassageMeaning}</p>` : ''}
                </div>` : ''}
                ${renderQuestions(sp.SpeakingQuestions || [], 'orange')}
            </div>
        </div>`).join('');
    }

    // ── Generic question renderer (shared) ────────────────────────
    function renderQuestions(questions, color) {
        if (!questions.length) {
            return `<p class="text-gray-500 text-sm italic">Chưa có câu hỏi cho phần này.</p>`;
        }
        const bgMap    = { indigo:'bg-gray-800/50', purple:'bg-purple-900/20', orange:'bg-gray-800/50' };
        const borderMap= { indigo:'border-gray-700', purple:'border-purple-700/30', orange:'border-orange-700/20' };
        const numBg    = { indigo:'bg-indigo-600/25 text-indigo-300', purple:'bg-purple-600/25 text-purple-300', orange:'bg-orange-600/25 text-orange-300' };
        const btnColor = { indigo:'text-indigo-400 border-indigo-500/30 hover:bg-indigo-500/10', purple:'text-purple-400 border-purple-500/30 hover:bg-purple-500/10', orange:'text-orange-400 border-orange-500/30 hover:bg-orange-500/10' };
        const ansColor = { indigo:'border-green-500/30', purple:'border-purple-500/30', orange:'border-green-500/30' };
        const ansTxt   = { indigo:'text-green-300', purple:'text-purple-300', orange:'text-green-300' };

        return `<div class="space-y-4">
            ${questions.map((q, qi) => `
            <div class="${bgMap[color]} border ${borderMap[color]} rounded-xl p-4">
                <div class="flex items-start gap-3 mb-3">
                    <span class="w-6 h-6 rounded-full ${numBg[color]} flex items-center justify-center text-xs font-bold flex-shrink-0">${qi + 1}</span>
                    <div class="flex-1">
                        <p class="text-white jp-text font-medium">${q.Question || ''}</p>
                        ${q.QuestionRomaji  ? `<p class="text-gray-500 text-sm mt-0.5">${q.QuestionRomaji}</p>`  : ''}
                        ${q.QuestionMeaning ? `<p class="text-${color}-300 text-sm">${q.QuestionMeaning}</p>` : ''}
                    </div>
                    <button onclick="speak('${esc(q.Question)}', 'ja-JP')"
                            class="${btnColor[color]} border px-2.5 py-1.5 rounded-lg text-xs transition-all flex-shrink-0 flex items-center gap-1">
                        <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5L6 9H2v6h4l5 4V5zM19.07 4.93a10 10 0 010 14.14M15.54 8.46a5 5 0 010 7.07"/></svg>
                    </button>
                </div>
                ${q.Answer ? `
                <details class="text-sm">
                    <summary class="text-gray-500 hover:text-white cursor-pointer select-none flex items-center gap-1">
                        <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/></svg>
                        Xem đáp án mẫu
                    </summary>
                    <div class="mt-2 pl-3 border-l-2 ${ansColor[color]}">
                        <p class="${ansTxt[color]} jp-text">${q.Answer}</p>
                        ${q.AnswerRomaji  ? `<p class="text-gray-500 text-xs mt-1">${q.AnswerRomaji}</p>`  : ''}
                        ${q.AnswerMeaning ? `<p class="text-indigo-300 text-xs">${q.AnswerMeaning}</p>` : ''}
                    </div>
                </details>` : ''}
                <div class="flex items-center gap-3 mt-3">
                    <div class="rec-btn" style="width:44px;height:44px;font-size:18px"
                         id="rec-q-${q.Id}"
                         onclick="toggleRecord('rec-q-${q.Id}','stat-q-${q.Id}','${esc(q.Question)}','res-q-${q.Id}', false,'${esc(q.Answer || '')}')">🎤</div>
                    <span class="text-gray-500 text-xs" id="stat-q-${q.Id}">Nhấn để trả lời</span>
                </div>
                <div id="res-q-${q.Id}" class="hidden mt-2"></div>
            </div>`).join('')}
        </div>`;
    }

    // ── Generic fallback ──────────────────────────────────────────
    function renderGenericSpeaking(sp, si) {
        return `
        <div class="bg-gray-900/60 border border-gray-800 rounded-2xl overflow-hidden mb-5">
            <div class="flex items-center gap-3 p-5 border-b border-gray-800">
                <div class="w-10 h-10 rounded-xl bg-red-600/20 flex items-center justify-center">
                    <svg width="18" height="18" fill="none" stroke="#f87171" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>
                </div>
                <h3 class="font-bold text-white">${sp.Topic || 'Phần ' + (si + 1)}</h3>
            </div>
            <div class="p-5">
                ${sp.Passage ? `<div class="passage-box mb-4"><p class="text-white jp-text text-lg leading-loose">${sp.Passage}</p></div>` : ''}
                ${renderQuestions(sp.SpeakingQuestions || [], 'indigo')}
            </div>
        </div>`;
    }

})();

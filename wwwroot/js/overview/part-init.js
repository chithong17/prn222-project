// ══════════════════════════════════════════════════════════════════════════════
// part-init.js — Bootstrap, sidebar, and content router for the Part page
// Must be loaded LAST (depends on all other part-*.js modules)
// ══════════════════════════════════════════════════════════════════════════════

// ── URL param ─────────────────────────────────────────────────────────────────
const overviewPartId = parseInt(window.location.pathname.split('/').filter(Boolean).pop()) || 0;

// ── Shared state (referenced by part-exam.js / part-helpers.js) ───────────────
let currentPartType  = '';
let currentPartTitle = '';
let selectedGroup    = null;

// ── Type configuration (light theme) ─────────────────────────────────────────
const TYPE_CONFIG = {
    SPEAKING:    { icon: '<svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11a7 7 0 01-7 7m0 0a7 7 0 01-7-7m7 7v4m0 0H8m4 0h4m-4-8a3 3 0 01-3-3V5a3 3 0 116 0v6a3 3 0 01-3 3z"/></svg>', label: 'Luyện nói',   color: 'from-red-50 to-white',      border: 'border-red-200',    badge: 'badge-speaking', accent: '#dc2626',  accentBg: 'rgba(239,68,68,0.08)'    },
    MIDDLE_EXAM: { icon: '<svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4"/></svg>', label: 'Thi giữa kỳ', color: 'from-amber-50 to-white',     border: 'border-amber-200',  badge: 'badge-middle',   accent: '#d97706',  accentBg: 'rgba(245,158,11,0.08)'   },
    FINAL_EXAM:  { icon: '🏆', label: 'Thi cuối kỳ', color: 'from-violet-50 to-white',    border: 'border-violet-200', badge: 'badge-final',    accent: '#7c3aed',  accentBg: 'rgba(124,58,237,0.08)'   },
    EXAM:        { icon: '<svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 14l9-5-9-5-9 5 9 5z"/><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 14l6.16-3.422a12.083 12.083 0 01.665 6.479A11.952 11.952 0 0012 20.055a11.952 11.952 0 00-6.824-2.998 12.078 12.078 0 01.665-6.479L12 14z"/></svg>', label: 'Bài thi',      color: 'from-cyan-50 to-white',      border: 'border-cyan-200',   badge: 'badge-exam',     accent: '#0891b2',  accentBg: 'rgba(130,218,230,0.12)'  },
};

// ── Entry point ───────────────────────────────────────────────────────────────
document.addEventListener('DOMContentLoaded', init);

async function init() {
    try {
        const coursesData = await apiFetch('/api/courses');
        const courses     = coursesData?.Result || [];

        let foundPart = null, allParts = [], courseCode = '', overviewTitle = '';

        outer:
        for (const c of courses) {
            const ovData = await apiFetch('/api/overviews/course/' + c.Id);
            for (const ov of (ovData?.Result || [])) {
                const p = (ov.OverviewParts || []).find(x => x.Id === overviewPartId);
                if (p) {
                    foundPart     = p;
                    allParts      = ov.OverviewParts || [];
                    courseCode    = c.Code;
                    overviewTitle = ov.OverviewTitle || 'Tổng ôn';

                    const backLink = document.getElementById('back-link');
                    const backText = document.getElementById('back-text');
                    if (backLink && courseCode) backLink.href = '/course/detail/' + courseCode;
                    if (backText) backText.textContent = overviewTitle;

                    break outer;
                }
            }
        }

        if (!foundPart) { showError('Không tìm thấy nội dung.'); return; }

        currentPartType  = foundPart.Type  || '';
        currentPartTitle = foundPart.Title || TYPE_CONFIG[currentPartType]?.label || currentPartType;

        buildSidebar(allParts);
        await loadPartContent();

    } catch (e) {
        console.error(e);
        showError('Lỗi tải dữ liệu: ' + e.message);
    }
}

// ── Sidebar ───────────────────────────────────────────────────────────────────
function buildSidebar(parts) {
    const el = document.getElementById('sidebar-parts');
    el.innerHTML = parts.map(p => {
        const type = p.Type || '';
        const cfg  = TYPE_CONFIG[type] || { icon: '📄', label: type, badge: '' };
        return `
        <a href="/overview/part/${p.Id}" class="ov-sidebar-item${p.Id === overviewPartId ? ' active' : ''}">
            <span>${cfg.icon}</span>
            <span class="flex-1 truncate text-sm">${p.Title || cfg.label}</span>
            <span class="ov-type-badge ${cfg.badge}">${cfg.label}</span>
        </a>`;
    }).join('');
}

// ── Content router ────────────────────────────────────────────────────────────
async function loadPartContent() {
    const type = currentPartType;
    if (type === 'SPEAKING') {
        await loadSpeakingList();
    } else if (type === 'MIDDLE_EXAM' || type === 'FINAL_EXAM' || type === 'EXAM') {
        await loadExamList();
    } else {
        showContent(`<div class="text-center py-20 text-gray-400">Loại nội dung chưa hỗ trợ: ${type}</div>`);
    }
}

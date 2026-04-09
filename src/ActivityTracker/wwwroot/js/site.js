// ── Category colours for calendar dots ──────────────────────────────────────
var CAT_COLORS = {
    Teaching: '#185FA5', Yoga: '#3B6D11', Gym: '#854F0B',
    Study: '#533AB7', Other: '#5F5E5A'
};

// ── Calendar state ───────────────────────────────────────────────────────────
var _calYear, _calMonth, _calDots = {}, _selDate;

function initCalendar(dots, selectedDate) {
    _calDots = dots || {};
    _selDate = selectedDate;
    var parts = selectedDate.split('-');
    _calYear = parseInt(parts[0]);
    _calMonth = parseInt(parts[1]);
    renderCal();
}

function calNav(dir) {
    _calMonth += dir;
    if (_calMonth > 12) { _calMonth = 1; _calYear++; }
    if (_calMonth < 1)  { _calMonth = 12; _calYear--; }
    _calDots = {}; // dots only loaded for selected month; clear on nav
    renderCal();
}

function renderCal() {
    var months = ['January','February','March','April','May','June',
                  'July','August','September','October','November','December'];
    var lbl = document.getElementById('cal-month-label');
    if (lbl) lbl.textContent = months[_calMonth - 1] + ' ' + _calYear;

    var grid = document.getElementById('cal-grid');
    if (!grid) return;

    var html = '';
    var dayLabels = ['Su','Mo','Tu','We','Th','Fr','Sa'];
    dayLabels.forEach(function(d) {
        html += '<div class="cal-day-label">' + d + '</div>';
    });

    var firstDay = new Date(_calYear, _calMonth - 1, 1).getDay();
    var daysInMonth = new Date(_calYear, _calMonth, 0).getDate();
    var prevDays = new Date(_calYear, _calMonth - 1, 0).getDate();
    var todayStr = todayDateStr();

    // Prev month padding
    for (var i = firstDay - 1; i >= 0; i--) {
        var d = prevDays - i;
        var m = _calMonth - 1 === 0 ? 12 : _calMonth - 1;
        var y = _calMonth - 1 === 0 ? _calYear - 1 : _calYear;
        var ds = dateStr(y, m, d);
        html += '<div class="cal-day other-month" data-date="' + ds + '">' + d + '</div>';
    }

    // Current month
    for (var day = 1; day <= daysInMonth; day++) {
        var ds = dateStr(_calYear, _calMonth, day);
        var cls = 'cal-day';
        if (ds === todayStr) cls += ' today';
        if (ds === _selDate) cls += ' selected';
        var dots = buildDots(ds);
        html += '<div class="' + cls + '" data-date="' + ds + '">' + day + dots + '</div>';
    }

    // Next month padding
    var total = firstDay + daysInMonth;
    var rows = Math.ceil(total / 7) * 7;
    var nextDay = 1;
    for (var i = total; i < rows; i++, nextDay++) {
        var m = _calMonth + 1 === 13 ? 1 : _calMonth + 1;
        var y = _calMonth + 1 === 13 ? _calYear + 1 : _calYear;
        var ds = dateStr(y, m, nextDay);
        html += '<div class="cal-day other-month" data-date="' + ds + '">' + nextDay + '</div>';
    }

    grid.innerHTML = html;

    // Click handlers
    grid.querySelectorAll('.cal-day').forEach(function(el) {
        el.addEventListener('click', function() {
            var d = el.getAttribute('data-date');
            navigateToDate(d);
        });
    });
}

function buildDots(ds) {
    var day = parseInt(ds.split('-')[2]);
    var cats = _calDots[day];
    if (!cats || cats.length === 0) return '';
    var html = '<div class="dot-row">';
    cats.slice(0, 4).forEach(function(c) {
        html += '<div class="dot" style="background:' + (CAT_COLORS[c] || '#888') + '"></div>';
    });
    return html + '</div>';
}

function navigateToDate(ds) {
    var base = window.location.pathname;
    // figure out view from CURRENT_VIEW global
    var view = (typeof CURRENT_VIEW !== 'undefined') ? CURRENT_VIEW : 'day';
    var cats = (typeof CATS !== 'undefined') ? CATS : 'all';
    var url;
    if (view === 'week') {
        url = '/Home/Week?date=' + ds + '&cats=' + encodeURIComponent(cats);
    } else if (view === 'month') {
        var parts = ds.split('-');
        url = '/Home/Month?year=' + parts[0] + '&month=' + parseInt(parts[1]) + '&cats=' + encodeURIComponent(cats);
    } else {
        url = '/Home/Index?date=' + ds + '&cats=' + encodeURIComponent(cats);
    }
    window.location.href = url;
}

function updateCats(view) {
    var checked = [];
    document.querySelectorAll('.cat-filter input[type=checkbox]').forEach(function(cb) {
        if (cb.checked) checked.push(cb.getAttribute('data-cat'));
    });
    var catsParam = checked.length === 5 ? 'all' : checked.join(',');
    var cats = catsParam || 'none';
    var selDate = (typeof SELECTED_DATE !== 'undefined') ? SELECTED_DATE : todayDateStr();
    var parts = selDate.split('-');

    var url;
    view = view || (typeof CURRENT_VIEW !== 'undefined' ? CURRENT_VIEW : 'day');
    if (view === 'week') {
        url = '/Home/Week?date=' + selDate + '&cats=' + encodeURIComponent(cats);
    } else if (view === 'month') {
        url = '/Home/Month?year=' + parts[0] + '&month=' + parseInt(parts[1]) + '&cats=' + encodeURIComponent(cats);
    } else {
        url = '/Home/Index?date=' + selDate + '&cats=' + encodeURIComponent(cats);
    }
    window.location.href = url;
}

// ── Productivity picker ──────────────────────────────────────────────────────
function setProd(value, btn) {
    document.querySelectorAll('.prod-pick-btn').forEach(function(b) {
        b.classList.remove('selected');
    });
    btn.classList.add('selected');
    var h = document.getElementById('prod-hidden');
    if (h) h.value = value;
}

// ── Other reason toggle ──────────────────────────────────────────────────────
function toggleOtherReason(cb) {
    var box = document.getElementById('other-reason-box');
    if (box) box.classList.toggle('visible', cb.checked);
}

// ── Link / image rows ────────────────────────────────────────────────────────
function addLinkRow() {
    var container = document.getElementById('link-rows');
    if (!container) return;
    var row = document.createElement('div');
    row.className = 'link-row';
    row.innerHTML = '<input type="text" name="linkItems" class="form-control" placeholder="https://..." />'
        + '<button type="button" class="btn-small" onclick="this.parentElement.remove()">&#10005;</button>';
    container.appendChild(row);
    row.querySelector('input').focus();
}

function addImgRow() {
    var container = document.getElementById('img-rows');
    if (!container) return;
    var row = document.createElement('div');
    row.className = 'link-row';
    row.innerHTML = '<input type="text" name="imgItems" class="form-control" placeholder="https://..." />'
        + '<button type="button" class="btn-small" onclick="this.parentElement.remove()">&#10005;</button>';
    container.appendChild(row);
    row.querySelector('input').focus();
}

// Pack link/img inputs into hidden fields before form submit
function packLinks() {
    // Links
    var linkInputs = document.querySelectorAll('#link-rows input[name=linkItems]');
    var links = [];
    linkInputs.forEach(function(inp) { if (inp.value.trim()) links.push(inp.value.trim()); });
    var lh = document.getElementById('links-hidden');
    if (lh) lh.value = links.join('\n');

    // Images
    var imgInputs = document.querySelectorAll('#img-rows input[name=imgItems]');
    var imgs = [];
    imgInputs.forEach(function(inp) { if (inp.value.trim()) imgs.push(inp.value.trim()); });
    var ih = document.getElementById('imgs-hidden');
    if (ih) ih.value = imgs.join('\n');
}

// ── Helpers ──────────────────────────────────────────────────────────────────
function dateStr(y, m, d) {
    return y + '-' + String(m).padStart(2, '0') + '-' + String(d).padStart(2, '0');
}

function todayDateStr() {
    var t = new Date();
    return dateStr(t.getFullYear(), t.getMonth() + 1, t.getDate());
}

// シンプルなハンバーガーメニューの初期化
document.addEventListener('DOMContentLoaded', function() {
    initializeNavbar();
});

// Blazorでページが変更された後も初期化
window.addEventListener('enhanced:load', function() {
    setTimeout(initializeNavbar, 100);
});

function initializeNavbar() {
    const navbarToggler = document.querySelector('.navbar-toggler');
    const navbarCollapse = document.querySelector('.navbar-collapse');
    
    if (navbarToggler && navbarCollapse) {
        // 既存のイベントリスナーを削除して重複を避ける
        navbarToggler.replaceWith(navbarToggler.cloneNode(true));
        const newToggler = document.querySelector('.navbar-toggler');
        
        newToggler.addEventListener('click', function(e) {
            e.preventDefault();
            
            // Bootstrapの標準的なトグル動作
            if (navbarCollapse.classList.contains('show')) {
                navbarCollapse.classList.remove('show');
                newToggler.setAttribute('aria-expanded', 'false');
            } else {
                navbarCollapse.classList.add('show');
                newToggler.setAttribute('aria-expanded', 'true');
            }
        });
        
        // ナビゲーションリンクがクリックされたときにメニューを閉じる（モバイル表示時）
        const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
        navLinks.forEach(link => {
            link.addEventListener('click', () => {
                if (window.innerWidth < 992) {
                    navbarCollapse.classList.remove('show');
                    newToggler.setAttribute('aria-expanded', 'false');
                }
            });
        });
        
        console.log('Navbar initialized successfully');
    } else {
        console.log('Navbar elements not found');
    }
}
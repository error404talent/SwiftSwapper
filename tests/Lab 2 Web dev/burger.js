
// ========================================
// MOBILE BURGER MENU
// ========================================

const burger = document.querySelector('.burger');
const navigation = document.querySelector('.nav');

if (burger && navigation) {

    function openMenu() {
        burger.classList.add('burger--active');
        navigation.classList.add('nav--active');

        burger.setAttribute('aria-expanded', 'true');
        burger.setAttribute('aria-label', 'Закрыть меню');

        document.body.style.overflow = 'hidden';
    }

    function closeMenu() {
        burger.classList.remove('burger--active');
        navigation.classList.remove('nav--active');

        burger.setAttribute('aria-expanded', 'false');
        burger.setAttribute('aria-label', 'Открыть меню');

        document.body.style.overflow = '';
    }

    function toggleMenu() {
        const isOpen =
            burger.getAttribute('aria-expanded') === 'true';

        if (isOpen) {
            closeMenu();
        } else {
            openMenu();
        }
    }

    // Burger click
    burger.addEventListener('click', toggleMenu);

    // Close after clicking a navigation link
    navigation.querySelectorAll('.nav__link').forEach(link => {
        link.addEventListener('click', closeMenu);
    });

    // Close with Escape
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape') {
            closeMenu();
        }
    });

    // Close when clicking outside the navigation
    document.addEventListener('click', event => {
        const isOpen =
            burger.getAttribute('aria-expanded') === 'true';

        if (
            isOpen &&
            !navigation.contains(event.target) &&
            !burger.contains(event.target)
        ) {
            closeMenu();
        }
    });

    // Close if the viewport becomes desktop-sized
    window.addEventListener('resize', () => {
        if (window.innerWidth > 767) {
            closeMenu();
        }
    });

}

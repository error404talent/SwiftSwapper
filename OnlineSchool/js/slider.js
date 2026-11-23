
document.addEventListener("DOMContentLoaded", function () {
    const slides = document.querySelectorAll(".school-slide");
    const dots = document.querySelectorAll(".school-slider__dot");
    const previousButton = document.getElementById("previous-slide");
    const nextButton = document.getElementById("next-slide");

    if (!slides.length || !dots.length) return;

    let currentSlide = 0;

    function showSlide(index) {
        currentSlide = (index + slides.length) % slides.length;

        slides.forEach((slide, i) => {
            slide.classList.toggle("school-slide--active", i === currentSlide);
        });

        dots.forEach((dot, i) => {
            dot.classList.toggle("school-slider__dot--active", i === currentSlide);
            dot.setAttribute("aria-current", i === currentSlide ? "true" : "false");
        });
    }

    previousButton.addEventListener("click", function () {
        showSlide(currentSlide - 1);
    });

    nextButton.addEventListener("click", function () {
        showSlide(currentSlide + 1);
    });

    dots.forEach((dot, index) => {
        dot.addEventListener("click", function () {
            showSlide(index);
        });
    });

    showSlide(0);
});

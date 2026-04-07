const surfaces = document.querySelectorAll("[data-tilt-surface]");
const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

if (!reduceMotion) {
    surfaces.forEach((surface) => {
        const strength = Number(surface.getAttribute("data-tilt-strength") ?? "10");

        surface.addEventListener("mousemove", (event) => {
            const rect = surface.getBoundingClientRect();
            const x = event.clientX - rect.left;
            const y = event.clientY - rect.top;
            const rotateY = ((x / rect.width) - 0.5) * strength;
            const rotateX = (0.5 - (y / rect.height)) * strength;

            surface.style.transform = `perspective(1400px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) translateY(-2px)`;
        });

        surface.addEventListener("mouseleave", () => {
            surface.style.transform = "";
        });
    });
}

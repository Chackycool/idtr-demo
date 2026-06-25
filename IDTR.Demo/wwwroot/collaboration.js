let dotNetReference;
let lastSentAt = 0;

function describeTarget(target) {
    const element = target instanceof Element ? target : null;
    if (!element) return "сторінка";

    const field = element.closest("input, textarea, [role='textbox'], button, a");
    if (field) {
        return field.getAttribute("aria-label")
            || field.getAttribute("placeholder")
            || field.textContent?.trim().slice(0, 40)
            || field.tagName.toLowerCase();
    }

    const heading = element.closest("section, main, div")?.querySelector("h1, h2, h3, h4, h5, h6");
    return heading?.textContent?.trim().slice(0, 40) || "сторінка";
}

function publishPointer(clientX, clientY, target) {
    const now = performance.now();
    if (!dotNetReference || now - lastSentAt < 80) return;

    lastSentAt = now;
    dotNetReference.invokeMethodAsync(
        "ReceiveCursor",
        Math.max(0, Math.min(1, clientX / window.innerWidth)),
        Math.max(0, Math.min(1, clientY / window.innerHeight)),
        describeTarget(target));
}

function onMouseMove(event) {
    publishPointer(event.clientX, event.clientY, event.target);
}

function onTouchMove(event) {
    const touch = event.touches[0];
    if (touch) publishPointer(touch.clientX, touch.clientY, event.target);
}

export function start(reference) {
    dotNetReference = reference;
    document.addEventListener("mousemove", onMouseMove, { passive: true });
    document.addEventListener("touchmove", onTouchMove, { passive: true });
}

export function stop() {
    document.removeEventListener("mousemove", onMouseMove);
    document.removeEventListener("touchmove", onTouchMove);
    dotNetReference = undefined;
}

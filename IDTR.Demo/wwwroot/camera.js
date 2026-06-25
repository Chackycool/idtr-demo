let mediaStream;
let startPromise;
let dotNetReference;
let preparedButton;
let preparedHandler;
let isStopping = false;
let requestGeneration = 0;

function friendlyError(error) {
    switch (error?.name) {
        case "NotAllowedError":
            return "Доступ до камери заборонено. Дозвольте камеру в налаштуваннях браузера.";
        case "NotFoundError":
            return "Камеру на цьому пристрої не знайдено.";
        case "NotReadableError":
            return "Камера зайнята іншою програмою або недоступна.";
        case "OverconstrainedError":
            return "Камера не підтримує запитані параметри.";
        default:
            return "Не вдалося ввімкнути камеру.";
    }
}

function isActive() {
    return !!mediaStream?.getVideoTracks().some(track => track.readyState === "live");
}

async function startCamera() {
    if (isActive()) return { success: true, error: null };
    if (!navigator.mediaDevices?.getUserMedia) {
        return { success: false, error: "Браузер не підтримує доступ до камери або сторінка відкрита без HTTPS." };
    }

    const generation = ++requestGeneration;
    try {
        const requestedStream = await navigator.mediaDevices.getUserMedia({
            video: { facingMode: "user" },
            audio: false
        });
        if (generation !== requestGeneration) {
            requestedStream.getTracks().forEach(track => track.stop());
            return { success: false, error: "Запит камери скасовано." };
        }
        mediaStream = requestedStream;
        return { success: true, error: null };
    } catch (error) {
        mediaStream = undefined;
        return { success: false, error: friendlyError(error) };
    }
}

function attachEndedHandler() {
    const track = mediaStream?.getVideoTracks()[0];
    if (!track) return;

    track.onended = () => {
        mediaStream = undefined;
        startPromise = undefined;
        if (!isStopping) dotNetReference?.invokeMethodAsync("CameraStopped");
    };
}

export function prepare(buttonId) {
    const button = document.getElementById(buttonId);
    if (!button || button === preparedButton) return;

    if (preparedButton && preparedHandler) {
        preparedButton.removeEventListener("click", preparedHandler, true);
    }

    preparedButton = button;
    preparedHandler = () => {
        if (!isActive()) startPromise = startCamera();
    };
    preparedButton.addEventListener("click", preparedHandler, true);
}

export async function getStartResult(reference) {
    dotNetReference = reference;
    const result = await (startPromise ?? startCamera());
    if (result.success) attachEndedHandler();
    else startPromise = undefined;
    return result;
}

export function stop() {
    requestGeneration++;
    isStopping = true;
    mediaStream?.getTracks().forEach(track => track.stop());
    mediaStream = undefined;
    startPromise = undefined;
    dotNetReference = undefined;
    isStopping = false;
}

export function dispose() {
    stop();
    if (preparedButton && preparedHandler) {
        preparedButton.removeEventListener("click", preparedHandler, true);
    }
    preparedButton = undefined;
    preparedHandler = undefined;
}

// The published page is static. Start the entire .NET runtime only on export.
let startup;
function startBlazor() {
    return startup ??= new Promise((resolve, reject) => {
        const script = document.createElement('script');
        script.setAttribute('autostart', 'false');
        script.src = new URL('_framework/blazor.webassembly.js', document.baseURI).href;
        script.onload = resolve;
        script.onerror = () => reject(new Error('Could not load Blazor.'));
        document.body.append(script);
    }).then(() => window.Blazor.start());
}

const trigger = document.getElementById('pdf-trigger');
if (trigger) {
    const label = trigger.querySelector('span');
    const status = document.getElementById('pdf-startup-status');
    const target = document.getElementById('pdf-component');

    trigger.addEventListener('click', async () => {
        if (trigger.dataset.failed) {
            window.location.reload();
            return;
        }

        trigger.disabled = true;
        trigger.setAttribute('aria-busy', 'true');
        label.textContent = 'Preparing PDF…';
        status.hidden = false;
        status.textContent = 'Loading the local PDF engine. This is only needed once per visit.';

        try {
            await startBlazor();
            // The component generates the first PDF automatically; no second click is needed.
            await window.Blazor.rootComponents.add(target, 'cv-download', { autoGenerate: true });
            trigger.remove();
            status.remove();
        } catch (error) {
            console.error('PDF engine startup failed:', error);
            trigger.disabled = false;
            trigger.removeAttribute('aria-busy');
            trigger.dataset.failed = 'true';
            label.textContent = 'Reload to retry';
            status.textContent = 'Unable to load the PDF engine. Reload the page and try again.';
        }
    });
} else {
    // The ungenerated dotnet run development shell still supports the Razor preview.
    try {
        await startBlazor();
        const app = document.getElementById('app');
        app.replaceChildren();
        await window.Blazor.rootComponents.add(app, 'portfolio', {});
    } catch (error) {
        console.error('Portfolio preview startup failed:', error);
        document.getElementById('blazor-error-ui').style.display = 'block';
    }
}

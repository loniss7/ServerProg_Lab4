document.getElementById("emailForm")?.addEventListener("submit", async (e) => {
    e.preventDefault();

    const resultDiv = document.getElementById("result");
    if (!resultDiv) {
        return;
    }

    resultDiv.style.display = "none";

    const data = {
        email: document.getElementById("email")?.value
    };

    try {
        const response = await fetch("/api/send-email", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });

        const result = await response.json();

        resultDiv.className = `result mt-2 text-sm ${response.ok ? "success" : "error"}`;
        resultDiv.textContent = response.ok
            ? `✅ ${result.message}`
            : `❌ ${result.error ?? "Server error"}`;
        resultDiv.style.display = "block";

        if (response.ok) {
            document.getElementById("emailForm")?.reset();
        }
    } catch (err) {
        resultDiv.className = "result mt-2 text-sm error";
        resultDiv.textContent = `❌ Ошибка сети или сервера: ${err.message}`;
        resultDiv.style.display = "block";
    }
});

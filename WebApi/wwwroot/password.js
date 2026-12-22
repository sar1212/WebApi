const weakPasswordResponse = "Weak password";

async function checkPass() {
    const password = document.querySelector("#newPassword").value;
    if (!password) return;

    const message = document.querySelector("#er2");
    message.textContent = "";

    try {
        const response = await fetch("/api/Password", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(password)
        });
        if (!response.ok) {
            message.textContent = "לא ניתן לבדוק את הסיסמה כעת";
            return;
        }

        // The score is 0-4; one is added so that even the weakest password shows on the bar.
        const score = await response.json();
        const progress = document.querySelector("#progress");
        progress.value = score + 1;
        progress.style.display = "flex";
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת, אנא נסה שוב";
    }
}

async function getSaveUserError(response, generalError) {
    if (response.status === 409)
        return "שם המשתמש כבר קיים במערכת";

    if (await response.text() === weakPasswordResponse)
        return "הסיסמה חלשה מידי!";

    return generalError;
}

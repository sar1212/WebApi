const emailInput = document.querySelector("#newUserName");
const passwordInput = document.querySelector("#newPassword");
const firstNameInput = document.querySelector("#firstName");
const lastNameInput = document.querySelector("#lastName");
const message = document.querySelector("#er2");

const user = JSON.parse(localStorage.getItem("user"));
if (user)
    showUser(user);
else
    window.location.href = "Home.html";

function showUser({ email, firstName, lastName }) {
    document.querySelector("#theName").textContent = firstName;
    emailInput.value = email;
    firstNameInput.value = firstName;
    lastNameInput.value = lastName;
}

function revealUpdating() {
    document.querySelector("#updating").style.display = "flex";
}

async function updateUser() {
    if (!emailInput.value || !passwordInput.value || !firstNameInput.value || !lastNameInput.value) {
        message.textContent = "אנא מלא את כל השדות";
        return;
    }

    try {
        const response = await fetch(`/api/users/${user.id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                email: emailInput.value,
                password: passwordInput.value,
                firstName: firstNameInput.value,
                lastName: lastNameInput.value
            })
        });
        if (!response.ok) {
            message.textContent = await getSaveUserError(response, "אירעה שגיאה במהלך העדכון, אנא בדוק את הפרטים");
            return;
        }

        const updatedUser = await response.json();
        localStorage.setItem("user", JSON.stringify(updatedUser));
        showUser(updatedUser);
        message.textContent = "העדכון בוצע בהצלחה";
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת, אנא נסה שוב";
    }
}

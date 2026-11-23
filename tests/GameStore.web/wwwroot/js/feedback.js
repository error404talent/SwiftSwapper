
document.getElementById("feedbackForm").addEventListener("submit", async function (event) {
    event.preventDefault();

    const subject = document.getElementById("subject").value;
    const feedbackMessage = document.getElementById("feedbackMessage").value;
    const rating = Number(document.getElementById("rating").value);
    const message = document.getElementById("message");

    const sessionToken = localStorage.getItem("sessionToken");

    if (!sessionToken) {
        message.textContent = "Please log in before submitting feedback.";
        message.style.color = "red";
        return;
    }

    try {
        const response = await fetch("http://localhost:5080/api/feedback", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "X-Session-Token": sessionToken
            },
            body: JSON.stringify({
                subject: subject,
                message: feedbackMessage,
                rating: rating
            })
        });

        const data = await response.json();

        if (!response.ok) {
            message.textContent = data.message || "Feedback submission failed.";
            message.style.color = "red";
            return;
        }

        message.textContent = "Feedback submitted successfully.";
        message.style.color = "green";

        document.getElementById("feedbackForm").reset();

    } catch (error) {
        message.textContent = "Could not connect to the server.";
        message.style.color = "red";
        console.error(error);
    }
});

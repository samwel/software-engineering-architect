const form = document.querySelector("#chat-form");
const promptInput = document.querySelector("#prompt");
const messagesElement = document.querySelector("#messages");
const errorElement = document.querySelector("#error");
const statusElement = document.querySelector("#status");
const sendButton = document.querySelector("#send");
const clearButton = document.querySelector("#clear");

let messages = [];

function renderMessages() {
  messagesElement.replaceChildren();

  if (messages.length === 0) {
    const emptyState = document.createElement("p");
    emptyState.className = "empty-state";
    emptyState.textContent = "Send a message to start chatting.";
    messagesElement.append(emptyState);
    clearButton.disabled = true;
    return;
  }

  for (const message of messages) {
    const bubble = document.createElement("p");
    bubble.className = `message ${message.role}`;

    const label = document.createElement("strong");
    label.textContent = message.role === "user" ? "You" : "Assistant";

    const content = document.createElement("span");
    content.textContent = message.content;

    bubble.append(label, content);
    messagesElement.append(bubble);
  }

  messagesElement.scrollTop = messagesElement.scrollHeight;
  clearButton.disabled = sendButton.disabled;
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const content = promptInput.value.trim();
  if (!content || sendButton.disabled) {
    return;
  }

  messages = [...messages, { role: "user", content }].slice(-12);
  renderMessages();
  promptInput.value = "";
  errorElement.hidden = true;
  statusElement.textContent = "Waiting for Azure OpenAI...";
  sendButton.disabled = true;
  clearButton.disabled = true;

  try {
    const response = await fetch("/api/chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ messages }),
    });
    const result = await response.json().catch(() => null);
    if (!response.ok) {
      throw new Error(
        result?.detail || `The request failed with HTTP ${response.status}.`,
      );
    }
    if (typeof result?.message !== "string" || !result.message.trim()) {
      throw new Error("The AI service returned an empty response.");
    }

    messages = [
      ...messages,
      { role: "assistant", content: result.message },
    ].slice(-12);
    statusElement.textContent = "";
  } catch (error) {
    errorElement.textContent = error.message;
    errorElement.hidden = false;
    statusElement.textContent = "";
  } finally {
    sendButton.disabled = false;
    clearButton.disabled = messages.length === 0;
    promptInput.focus();
    renderMessages();
  }
});

clearButton.addEventListener("click", () => {
  messages = [];
  errorElement.hidden = true;
  statusElement.textContent = "";
  renderMessages();
});

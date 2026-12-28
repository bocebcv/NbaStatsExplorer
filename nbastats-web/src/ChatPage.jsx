import { useEffect, useRef, useState } from "react";
import ReactMarkdown from "react-markdown";
import { sendChat } from "./api";

const EXAMPLES = [
  "Who had the most points per game in 2023?",
  "Compare LeBron James in 2022 and 2023",
  "Show the East standings for 2024",
];

function ChatPage() {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // Points to an empty element under the last message, used to scroll to the bottom.
  const endRef = useRef(null);

  useEffect(() => {
    endRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages, loading]);

  async function send(text) {
    const trimmed = text.trim();

    if (!trimmed || loading) {
      return;
    }

    const next = [...messages, { role: "user", text: trimmed }];
    setMessages(next);
    setInput("");
    setError(null);
    setLoading(true);

    try {
      const reply = await sendChat(next);
      setMessages([...next, { role: "assistant", text: reply.text }]);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  function handleSubmit(e) {
    // Prevent the browser from reloading the page when the form is submitted.
    e.preventDefault();
    send(input);
  }

  return (
    <div>
      <h1>Ask about the stats</h1>
      <p>
        Answers come from the app's own data (regular seasons 2022-23 to 2024-25). The model runs locally,
        so an answer can take a few seconds.
      </p>

      {messages.length === 0 && (
        <div className="chat-examples">
          {EXAMPLES.map((example) => (
            <button key={example} type="button" className="chat-example" onClick={() => send(example)}>
              {example}
            </button>
          ))}
        </div>
      )}

      <div className="chat-log">
        {messages.map((m, index) => (
          <div key={index} className={`chat-message ${m.role}`}>
            {m.role === "assistant" ? <ReactMarkdown>{m.text}</ReactMarkdown> : m.text}
          </div>
        ))}

        {loading && <div className="chat-message assistant">Thinking...</div>}

        <div ref={endRef} />
      </div>

      {error && <p>Error: {error}</p>}

      <form className="chat-form" onSubmit={handleSubmit}>
        <input
          type="text"
          placeholder="Ask a question..."
          value={input}
          maxLength={1000}
          onChange={(e) => setInput(e.target.value)}
          disabled={loading}
        />
        <button type="submit" disabled={loading || !input.trim()}>
          Send
        </button>
      </form>
    </div>
  );
}

export default ChatPage;
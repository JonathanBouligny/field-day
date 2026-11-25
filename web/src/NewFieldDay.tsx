import { useState } from "react";
import { useNavigate } from "react-router";
import { createFieldDay } from "./api";
import { STATUS_NAMES, type FieldDayStatus } from "./types";

export default function NewFieldDay() {
  const [date, setDate] = useState("");
  const [status, setStatus] = useState<FieldDayStatus>(0);
  const [error, setError] = useState<string | null>(null);
  const navigate = useNavigate();

  async function handleSubmit(e: React.SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    try {
      await createFieldDay(date, status);
      navigate("/");
    } catch (err) {
      setError((err as Error).message);
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <label>
        Date
        <input
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          required
        ></input>
      </label>
      <label>
        Status
        <select
          value={status}
          onChange={(e) => setStatus(Number(e.target.value) as FieldDayStatus)}
        >
          {STATUS_NAMES.map((name, i) => (
            <option key={i} value={i}>
              {name}
            </option>
          ))}
        </select>
      </label>
      <label>
        <button type="submit">Create</button>
        {error && <p>{error}</p>}
      </label>
    </form>
  );
}

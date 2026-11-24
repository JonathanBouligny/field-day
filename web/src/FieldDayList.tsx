import { useState, useEffect } from "react";
import { getFieldDays } from "./api";
import { STATUS_NAMES, type FieldDay } from "./types";
import { useBoolVariation } from "@launchdarkly/react-sdk";

export default function FieldDayList() {
  const showId = useBoolVariation("show-id-column", false);
  const [fieldDays, setFieldDays] = useState<FieldDay[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState<boolean>(true);

  useEffect(() => {
    let ignore = false;
    getFieldDays()
      .then((data) => {
        if (!ignore) {
          setFieldDays(data);
        }
      })
      .catch((error) => {
        if (!ignore) {
          setError(error.message);
        }
      })
      .finally(() => {
        if (!ignore) setLoading(false);
      });
    return () => {
      ignore = true;
    };
  }, []);

  if (loading) return <p>Loading</p>;
  if (error) return <p>{error}</p>;
  return (
    <table>
      <thead>
        <tr>
          <th>Date</th>
          <th>Status</th>
          {showId && <th>Id</th>}
        </tr>
      </thead>
      <tbody>
        {fieldDays.map((f) => (
          <tr key={f.id}>
            <td>{f.date}</td>
            <td>{STATUS_NAMES[f.status]}</td>
            {showId && <td>{f.id}</td>}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

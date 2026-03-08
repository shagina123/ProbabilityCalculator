import React, { useState } from "react";
import { ProbabilityRequest } from "../types/probabilityCalculator";
import { calculateProbability } from "../services/probabilityCalculator";

const ProbabilityCalculator: React.FC = () => {
  const [FirstProbability, setFirstProbability] = useState<number>(0);
  const [SecondProbability, setSecondProbability] = useState<number>(0);
  const [Type, setType] = useState<string>("Either");
  const [result, setResult] = useState<number | null>(null);
  const [error, setError] = useState<string>("");

  const handleCalculate = async () => {
    try {
      setError("");

      const request: ProbabilityRequest = {
        FirstProbability,
        SecondProbability,
        Type
      };

      const response = await calculateProbability(request);

      setResult(response.data.probabilityResult);
    } catch (err:any) {
    if (err?.errors) {
      // ASP.NET validation errors
      const messages = Object.values(err.errors).flat().join(", ");
      setError(messages);
    } else if (err?.message) {
      setError(err.message);
    } else {
      setError("Validation error");
    }
    }
  };

  return (
    <div style={{ maxWidth: 400, margin: "40px auto", fontFamily: "Arial" }}>
      <h2>Probability Calculator</h2>

      <div>
        <label>First Probability</label>
        <input
          type="number"
          min="0"
          max="1"
          step="0.01"
          value={FirstProbability}
          onChange={(e) => setFirstProbability(Number(e.target.value))}
        />
      </div>

      <div>
        <label>Second Probability</label>
        <input
          type="number"
          min="0"
          max="1"
          step="0.01"
          value={SecondProbability}
          onChange={(e) => setSecondProbability(Number(e.target.value))}
        />
      </div>

      <div>
        <label>Type</label>
        <select value={Type} onChange={(e) => setType(e.target.value)}>
          <option value="Either">Either</option>
          <option value="Both">Both</option>
        </select>
      </div>

      <button onClick={handleCalculate} style={{ marginTop: 10 }}>
        Calculate
      </button>

      {result !== null && (
        <div style={{ marginTop: 20, color: "green" }}>
          Result: {result}
        </div>
      )}

      {error && (
        <div style={{ marginTop: 20, color: "red" }}>
          {error}
        </div>
      )}
    </div>
  );
};

export default ProbabilityCalculator;
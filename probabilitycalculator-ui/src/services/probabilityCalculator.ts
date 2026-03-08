import axios from "axios";
import { ProbabilityRequest, ProbabilityResponse } from "../types/probabilityCalculator";

const API_URL = "https://localhost:7159/probabilitycalculator";

export const calculateProbability = async (
  request: ProbabilityRequest
): Promise<ProbabilityResponse> => {
  try {
    const response = await axios.post<ProbabilityResponse>(API_URL, request);
    return response.data;
  } catch (error: any) {

    if (axios.isAxiosError(error) && error.response) {
      throw error.response.data; // pass backend error to component
    }

    throw { message: "Unexpected error occurred" };
  }
};
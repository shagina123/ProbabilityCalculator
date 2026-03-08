export interface ProbabilityRequest {
  FirstProbability: number;
  SecondProbability: number;
  Type: string;
}

export interface ProbabilityResponse {
  status: number;
  data: {
    probabilityResult: number;
  };
}
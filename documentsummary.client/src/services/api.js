import axios from 'axios';

// Uses live Vercel environment variable in production, falls back to local backend
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7223';

export const summarizeDocument = async (file, length) => {
  const formData = new FormData();
  formData.append('file', file);
  formData.append('length', length);

  const response = await axios.post(`${API_BASE_URL}/api/document/summarize`, formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  });
  return response.data;
};

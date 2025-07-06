import axios from 'axios';

const API = axios.create({
  baseURL: 'http://localhost:5119/api',
});

// Intercepteur pour ajouter automatiquement le token à chaque requête
API.interceptors.request.use((config) => {
  const token = localStorage.getItem('token'); // Assure-toi que c'est bien "token"
  // console.log('TOKEN =>', token); // Décommente pour debug
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Récupérer les offres d'emploi sauvegardées
export async function getSavedJobs() {
  try {
    const response = await API.get('/jobs/saved');
    return response.data;
  } catch (error) {
    console.error('Error fetching saved jobs:', error);
    throw error;
  }
}

// Sauvegarder une offre d'emploi
export async function saveJob(jobId) {
  try {
    const response = await API.post(`/jobs/${jobId}/save`);
    return response.data;
  } catch (error) {
    console.error('Error saving job:', error);
    throw error;
  }
}
import axios from "axios";

const api = axios.create({
    baseURL: "http://localhost:5220/api" // ajustamos si cambia
});

export default api;

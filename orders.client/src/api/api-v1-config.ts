import axios from "axios";


const api = axios.create({
  // TODO: Get api url from config
  baseURL: 'https://localhost:7122/api/v1/'
})

export default api;

// D:/iSpanProject/EatMap_FrontEnd/src/api/maptiler.js
import api from './api';

export const mapTiler_apiKey = () => api.get('/customer/maptiler/key');

export const mapRestaurantList = (lng, lat) =>
    api.get('/customer/maptiler', {
        params: {
            userLat: lat,
            userLng: lng
        }
    });
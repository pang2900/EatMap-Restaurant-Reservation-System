```vue
<script setup>
import { defineProps, onMounted, onUnmounted, watch, defineEmits } from 'vue'
import { Map, Marker, Popup } from '@maptiler/sdk'
import * as maptiler from '@maptiler/sdk'
import '@maptiler/sdk/dist/maptiler-sdk.css'

import { mapTiler_apiKey } from '@/api/maptiler';

// 定義發射事件
const emit = defineEmits(['select-restaurant'])

const props = defineProps({
    coords: {
        type: Array,
        required: true,
    },
    RestData: Object
});

let map;
let userMarker;
const restaurantMarkers = [];

// 創建自定義用戶位置圖針（放大）
function createUserMarkerElement() {
    const el = document.createElement('div');
    el.className = 'custom-user-marker';
    el.innerHTML = `
        <div class="user-marker-inner">
            <div class="user-marker-dot"></div>
            <div class="user-marker-pulse"></div>
        </div>
    `;
    return el;
}

// 創建自定義餐廳圖針
function createRestaurantMarkerElement() {
    const el = document.createElement('div');
    el.className = 'custom-restaurant-marker';
    el.innerHTML = `
        <div class="restaurant-marker-inner">
            <svg width="24" height="24" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M8.5 14v6h2v-6h4v6h2v-6l1.5-1.5V9c0-1.1-.9-2-2-2h-7c-1.1 0-2 .9-2 2v3.5L8.5 14z" fill="white"/>
                <path d="M12 2C8.13 2 5 5.13 5 9c0 5.25 7 13 7 13s7-7.75 7-13c0-3.87-3.13-7-7-7z" fill="#ff6b6b"/>
                <circle cx="12" cy="9" r="3" fill="white"/>
            </svg>
        </div>
    `;
    return el;
}

// 創建美化的彈出視窗內容
function createPopupContent(restaurant) {
    const imageUrl = restaurant.imageUrl || '/images/default-restaurant.jpg';
    const categories = restaurant.categories ? restaurant.categories.slice(0, 3).join(' • ') : '';
    const distance = restaurant.distanceMeters ? `${restaurant.distanceMeters}m` : '';

    return `
        <div class="custom-popup">
            <div class="popup-image-container">
                <img src="${imageUrl}" alt="${restaurant.name || '未提供名稱'}" class="popup-image" 
                     onerror="this.src='/images/default-restaurant.jpg'">
                <div class="popup-distance">${distance}</div>
            </div>
            <div class="popup-content">
                <h3 class="popup-title">${restaurant.name?.trim() || '未提供名稱'}</h3>
                <div class="popup-info">
                    <div class="popup-address">
                        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"/>
                            <circle cx="12" cy="10" r="3"/>
                        </svg>
                        <span>${restaurant.address || '地址未提供'}</span>
                    </div>
                    ${restaurant.phone ? `
                        <div class="popup-phone">
                            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z"/>
                            </svg>
                            <span>${restaurant.phone}</span>
                        </div>
                    ` : ''}
                    ${categories ? `
                        <div class="popup-categories">
                            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <path d="M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"/>
                            </svg>
                            <span>${categories}</span>
                        </div>
                    ` : ''}
                    <div class="popup-cost">
                        <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                            <line x1="12" y1="1" x2="12" y2="23"/>
                            <path d="M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6"/>
                        </svg>
                        <span>平均消費: ${restaurant.averageCost || '未提供'}</span>
                    </div>
                    ${restaurant.serviceMode ? `
                        <div class="popup-service">
                            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                <circle cx="12" cy="12" r="10"/>
                                <polyline points="12,6 12,12 16,14"/>
                            </svg>
                            <span>${restaurant.serviceMode}</span>
                        </div>
                    ` : ''}
                </div>
            </div>
        </div>
    `;
}

onMounted(async () => {
    try {
        const apiKey = await mapTiler_apiKey();
        maptiler.config.apiKey = apiKey.data.apiKey;

        map = new Map({
            container: 'map',
            style: maptiler.MapStyle.STREETS,
            center: props.coords,
            zoom: 16,
            pitch: 30,
        });

        map.on('load', () => {
            // 禁用雙擊縮放
            map.doubleClickZoom.disable();

            // 創建用戶位置標記
            userMarker = new Marker({
                element: createUserMarkerElement(),
                draggable: true,
                anchor: 'center'
            })
                .setLngLat(props.coords)
                .setPopup(new Popup({
                    className: 'custom-popup-container'
                }).setHTML(`
                    <div class="custom-popup user-popup">
                        <div class="popup-content">
                            <h3 class="popup-title">📍 您的位置</h3>
                            <div class="popup-info">
                                <div class="popup-address">
                                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                                        <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z"/>
                                        <circle cx="12" cy="10" r="3"/>
                                    </svg>
                                    <span>當前定位位置</span>
                                </div>
                            </div>
                        </div>
                    </div>
                `))
                .addTo(map);

            // 用戶圖針滑鼠懸停顯示彈出視窗
            const userMarkerElement = userMarker.getElement();
            userMarkerElement.style.pointerEvents = 'all';
            userMarkerElement.addEventListener('mouseenter', () => {
                userMarker.togglePopup();
            });
            userMarkerElement.addEventListener('mouseleave', (e) => {
                const relatedTarget = e.relatedTarget;
                if (relatedTarget && relatedTarget.closest('.custom-popup-container')) {
                    return;
                }
                userMarker.togglePopup();
            });

            addRestaurantMarkers();

            // 禁用地圖移動時的過渡動畫
            map.on('movestart', () => {
                document.querySelectorAll('.custom-restaurant-marker').forEach(el => {
                    el.style.transition = 'none';
                });
            });
            map.on('moveend', () => {
                document.querySelectorAll('.custom-restaurant-marker').forEach(el => {
                    el.style.transition = 'transform 0.2s ease';
                });
            });
        });

        // 處理視窗大小變化
        window.addEventListener('resize', () => {
            map.resize();
        });
    } catch (err) {
        console.error('地圖初始化失敗', err);
    }
});

onUnmounted(() => {
    // 清理事件監聽器
    window.removeEventListener('resize', () => {
        map.resize();
    });
    if (userMarker) {
        const userMarkerElement = userMarker.getElement();
        userMarkerElement.removeEventListener('mouseenter', () => { });
        userMarkerElement.removeEventListener('mouseleave', () => { });
    }
    restaurantMarkers.forEach(({ marker }) => {
        const element = marker.getElement();
        element.removeEventListener('mouseenter', () => { });
        element.removeEventListener('mouseleave', () => { });
    });
});

watch(
    () => props.coords,
    (newVal) => {
        console.log('座標更新囉！', newVal);
        if (map && userMarker) {
            map.setCenter(newVal);
            userMarker.setLngLat(newVal);
        }
    }
);

watch(() => props.RestData, () => {
    addRestaurantMarkers();
}, { deep: true });

function addRestaurantMarkers() {
    // 清除現有標記
    restaurantMarkers.forEach(m => {
        const element = m.marker.getElement();
        element.removeEventListener('mouseenter', () => { });
        element.removeEventListener('mouseleave', () => { });
        element.removeEventListener('click', () => { }); // 清理 click 事件
        m.marker.remove();
    });
    restaurantMarkers.length = 0;

    // 添加餐廳標記
    props.RestData?.forEach(restaurant => {
        if (!restaurant.latitude || !restaurant.longitude) {
            console.warn(`無效坐標：${restaurant.name || '未提供名稱'}`);
            return;
        }

        const marker = new Marker({
            element: createRestaurantMarkerElement(),
            anchor: 'center'
        })
            .setLngLat([restaurant.longitude, restaurant.latitude])
            .setPopup(new Popup({
                className: 'custom-popup-container',
                maxWidth: '320px'
            }).setHTML(createPopupContent(restaurant)))
            .addTo(map);

        // 綁定滑鼠懸停事件
        const markerElement = marker.getElement();
        markerElement.style.pointerEvents = 'all';
        markerElement.addEventListener('mouseenter', () => {
            marker.togglePopup();
        });
        markerElement.addEventListener('mouseleave', (e) => {
            const relatedTarget = e.relatedTarget;
            if (relatedTarget && relatedTarget.closest('.custom-popup-container')) {
                return;
            }
            marker.togglePopup();
        });
        // 綁定點擊事件
        markerElement.addEventListener('click', () => {
            emit('select-restaurant', restaurant.restaurantId);
        });

        restaurantMarkers.push({ id: restaurant.restaurantId, marker });
    });
}

defineExpose({
    highlightMarker,
    resetMarker
});

function highlightMarker(id) {
    const markerObj = restaurantMarkers.find(m => m.id === id);
    if (markerObj) {
        const element = markerObj.marker.getElement();
        element.classList.add('highlighted');
    }
}

function resetMarker(id) {
    const markerObj = restaurantMarkers.find(m => m.id === id);
    if (markerObj) {
        const element = markerObj.marker.getElement();
        element.classList.remove('highlighted');
    }
}
</script>

<template>
    <div id="map" class="map-container"></div>
</template>

<style lang="css" scoped>
.map-container {
    height: calc(100vh - 50px);
    background-color: #f8f9fa;
    border-radius: 12px;
    overflow: hidden;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
    position: relative;
}

/* 用戶位置標記樣式（放大） */
:deep(.custom-user-marker) {
    width: 32px;
    height: 32px;
    cursor: pointer;
    pointer-events: all;
}

:deep(.user-marker-inner) {
    position: relative;
    width: 100%;
    height: 100%;
}

:deep(.user-marker-dot) {
    width: 16px;
    height: 16px;
    background: #007bff;
    border: 4px solid white;
    border-radius: 50%;
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    box-shadow: 0 2px 8px rgba(0, 123, 255, 0.4);
    z-index: 2;
}

:deep(.user-marker-pulse) {
    width: 32px;
    height: 32px;
    background: rgba(0, 123, 255, 0.2);
    border-radius: 50%;
    position: absolute;
    top: 0;
    left: 0;
    z-index: 1;
    animation: pulse 2s infinite;
}

@keyframes pulse {
    0% {
        transform: scale(1);
        opacity: 1;
    }

    100% {
        transform: scale(2);
        opacity: 0;
    }
}

/* 餐廳標記樣式 */
:deep(.custom-restaurant-marker) {
    width: 40px;
    height: 40px;
    cursor: pointer;
    pointer-events: all;
}

:deep(.custom-restaurant-marker:hover) {
    transform: scale(1.1);
}

:deep(.custom-restaurant-marker.highlighted) {
    filter: drop-shadow(0 0 8px #007bff);
    transform: scale(1.15);
}

:deep(.restaurant-marker-inner) {
    width: 100%;
    height: 100%;
    border-radius: 50% 50% 50% 0;
    background: #ff6b6b;
    transform: rotate(-45deg);
    display: flex;
    align-items: center;
    justify-content: center;
    border: 2px solid white;
    pointer-events: none;
    /* 子元素不攔截滑鼠事件 */
}

:deep(.restaurant-marker-inner svg) {
    transform: rotate(45deg);
    pointer-events: none;
    /* SVG 不攔截滑鼠事件 */
}

/* 彈出視窗樣式 */
:deep(.custom-popup-container) {
    z-index: 1000;
    pointer-events: none;
    /* 防止彈出視窗攔截滑鼠事件 */
}

:deep(.custom-popup-container .maplibregl-popup-content) {
    padding: 0;
    border-radius: 12px;
    box-shadow: 0 8px 32px rgba(0, 0, 0, 0.15);
    border: none;
    overflow: hidden;
    max-width: none !important;
    pointer-events: none;
    /* 確保內容不攔截滑鼠事件 */
}

:deep(.custom-popup) {
    min-width: 280px;
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
}

:deep(.popup-image-container) {
    position: relative;
    height: 120px;
    overflow: hidden;
}

:deep(.popup-image) {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
}

:deep(.popup-distance) {
    position: absolute;
    top: 8px;
    right: 8px;
    background: rgba(0, 0, 0, 0.7);
    color: white;
    padding: 4px 8px;
    border-radius: 12px;
    font-size: 12px;
    font-weight: 500;
}

:deep(.popup-content) {
    padding: 16px;
}

:deep(.popup-title) {
    margin: 0 0 12px 0;
    font-size: 18px;
    font-weight: 600;
    color: #2c3e50;
    line-height: 1.3;
}

:deep(.popup-info) {
    display: flex;
    flex-direction: column;
    gap: 8px;
}

:deep(.popup-address),
:deep(.popup-phone),
:deep(.popup-categories),
:deep(.popup-cost),
:deep(.popup-service) {
    display: flex;
    align-items: flex-start;
    gap: 8px;
    font-size: 14px;
    color: #6c757d;
    line-height: 1.4;
}

:deep(.popup-address svg),
:deep(.popup-phone svg),
:deep(.popup-categories svg),
:deep(.popup-cost svg),
:deep(.popup-service svg) {
    flex-shrink: 0;
    margin-top: 2px;
    color: #ff6b6b;
}

:deep(.popup-address span),
:deep(.popup-phone span),
:deep(.popup-categories span),
:deep(.popup-cost span),
:deep(.popup-service span) {
    flex: 1;
    word-break: break-all;
}

:deep(.user-popup) {
    min-width: 200px;
}

:deep(.user-popup .popup-title) {
    color: #007bff;
    font-size: 16px;
}

/* 彈出視窗箭頭樣式 */
:deep(.custom-popup-container .maplibregl-popup-tip) {
    border-top-color: white;
    border-width: 8px;
}

/* 響應式設計 */
@media (max-width: 768px) {
    .map-container {
        border-radius: 8px;
    }

    :deep(.custom-popup) {
        min-width: 240px;
    }

    :deep(.popup-image-container) {
        height: 100px;
    }

    :deep(.popup-content) {
        padding: 12px;
    }

    :deep(.popup-title) {
        font-size: 16px;
    }

    :deep(.popup-address),
    :deep(.popup-phone),
    :deep(.popup-categories),
    :deep(.popup-cost),
    :deep(.popup-service) {
        font-size: 13px;
    }
}
</style>
```
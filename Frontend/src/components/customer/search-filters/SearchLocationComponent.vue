<script setup>
import { ref } from 'vue';
import { mapTiler_apiKey } from '@/api/mapTiler';
const emit = defineEmits(['locationSelected']);

// 響應式資料
const searchQuery = ref('')
const searchResult = ref('')

// 台灣直轄市清單
const taiwanCities = [
    { name: '台北市', coords: [121.564922, 25.033371] },
    { name: '新北市', coords: [121.464011, 25.014346] },
    { name: '桃園市', coords: [121.300945, 24.991894] },
    { name: '台中市', coords: [120.673519, 24.147670] },
    { name: '台南市', coords: [120.211874, 22.997264] },
    { name: '高雄市', coords: [120.301456, 22.627244] },
];

// 搜尋功能
const handleSearch = async () => {
    if (searchQuery.value.trim()) {
        searchResult.value = `正在搜尋「${searchQuery.value}」的位置...`
        const apiKey = await mapTiler_apiKey();
        const res = await fetch(`https://api.maptiler.com/geocoding/${searchQuery.value}.json?key=${apiKey.data.apiKey}`);
        const data = await res.json();
        if (data.features.length > 0) {
            const [lng, lat] = data.features[0].center;
            setTimeout(() => {
                emit('locationSelected', lng, lat);
            }, 3000);
        } else {
            alert('找不到地點');
        }
        console.log('搜尋地點:', searchQuery.value)
    }
}

// 快速搜尋功能
const handleQuickSearch = (city) => {
    searchQuery.value = city.name
    searchResult.value = `正在定位到「${city.name}」...`
    setTimeout(() => {
        emit('locationSelected', city.coords[0], city.coords[1]);
    }, 3000);
}
</script>

<template>
    <div class="location-search">
        <!-- 漂亮的背景 -->
        <div class="background-container">
            <div class="bg-gradient"></div>
            <div class="bg-pattern"></div>
        </div>

        <!-- 主要內容 -->
        <div class="container-fluid h-100">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="col-12 col-md-8 col-lg-6">
                    <!-- 標題 -->
                    <div class="text-center mb-5">
                        <h1 class="display-4 fw-bold text-white title-animation">探索在地美食</h1>
                        <p class="lead text-white subtitle-animation">找到您想要的地點</p>
                    </div>

                    <!-- 搜尋欄 -->
                    <div class="mb-5 search-animation">
                        <div class="card border-0 shadow-lg search-card">
                            <div class="card-body p-2">
                                <div class="input-group">
                                    <input v-model="searchQuery" type="text"
                                        class="form-control form-control-lg border-0 search-input"
                                        placeholder="請輸入地點名稱..." @keyup.enter="handleSearch">
                                    <button @click="handleSearch" class="btn btn-primary btn-lg search-btn"
                                        type="button">
                                        <i class="fas fa-search">搜尋地點</i>
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>

                    <!-- 快速搜尋區塊 -->
                    <div class="mb-4 quick-search-animation">
                        <h4 class="text-center text-white mb-4 fw-semibold">快速搜尋</h4>
                        <div class="row g-3">
                            <div v-for="city in taiwanCities" :key="city" class="col-6 col-md-4">
                                <button @click="handleQuickSearch(city)"
                                    class="btn btn-outline-light btn-lg w-100 quick-btn">
                                    {{ city.name }}
                                </button>
                            </div>
                        </div>
                    </div>

                    <!-- 搜尋結果顯示 -->
                    <div v-if="searchResult" class="result-animation">
                        <div class="card border-0 shadow-lg result-card">
                            <div class="card-body text-center">
                                <h5 class="card-title text-primary mb-3 me-2">
                                    <i class="fas fa-map-marker-alt me-2"></i>
                                    搜尋中
                                </h5>
                                <p class="card-text text-muted mb-0 ms-2">{{ searchResult }}</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<style lang="css" scoped>
.location-search {
    position: relative;
    min-height: 100vh;
    overflow: hidden;
}

/* 背景設計 */
.background-container {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: -1;
    background: linear-gradient(rgba(0, 0, 0, 0.5), rgba(0, 0, 0, 0.5)),
        url('/src/images/search_bg.jpg') center center / cover no-repeat;
}

.bg-gradient {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    animation: gradientShift 8s ease-in-out infinite;
}

.bg-pattern {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-image:
        radial-gradient(circle at 20% 80%, rgba(255, 255, 255, 0.1) 0%, transparent 50%),
        radial-gradient(circle at 80% 20%, rgba(255, 255, 255, 0.1) 0%, transparent 50%);
    animation: patternMove 10s linear infinite;
}

@keyframes gradientShift {

    0%,
    100% {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    }

    50% {
        background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    }
}

@keyframes patternMove {
    0% {
        transform: translateX(0) translateY(0);
    }

    50% {
        transform: translateX(-20px) translateY(-20px);
    }

    100% {
        transform: translateX(0) translateY(0);
    }
}

/* 自訂樣式覆蓋 Bootstrap */
.search-card {
    background: rgba(255, 255, 255, 0.95) !important;
    backdrop-filter: blur(10px);
    border-radius: 50px !important;
    transition: all 0.3s ease;
}

.search-card:hover {
    transform: translateY(-2px);
    box-shadow: 0 1rem 3rem rgba(0, 0, 0, 0.2) !important;
}

.search-input {
    background: transparent !important;
    border-radius: 50px !important;
    padding: 1rem 1.5rem !important;
    font-size: 1.1rem !important;
}

.search-input:focus {
    box-shadow: none !important;
    border-color: transparent !important;
}

.search-btn {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
    border: none !important;
    border-radius: 50px !important;
    padding: 1rem 1.5rem !important;
    transition: all 0.3s ease;
}

.search-btn:hover {
    transform: scale(1.05);
    box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.3) !important;
}

.quick-btn {
    backdrop-filter: blur(10px);
    background: rgba(255, 255, 255, 0.1) !important;
    border: 2px solid rgba(255, 255, 255, 0.3) !important;
    border-radius: 25px !important;
    transition: all 0.3s ease;
    font-weight: 500;
}

.quick-btn:hover {
    background: rgba(255, 255, 255, 0.2) !important;
    border-color: rgba(255, 255, 255, 0.5) !important;
    transform: translateY(-2px);
    box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.2) !important;
}

.result-card {
    background: rgba(255, 255, 255, 0.95) !important;
    backdrop-filter: blur(10px);
    border-radius: 20px !important;
}

/* 動畫效果 */
.title-animation {
    animation: fadeInUp 1s ease-out;
    text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.3);
}

.subtitle-animation {
    animation: fadeInUp 1s ease-out 0.2s both;
    text-shadow: 1px 1px 2px rgba(0, 0, 0, 0.3);
}

.search-animation {
    animation: fadeInUp 1s ease-out 0.4s both;
}

.quick-search-animation {
    animation: fadeInUp 1s ease-out 0.6s both;
}

.result-animation {
    animation: fadeInUp 0.5s ease-out;
}

@keyframes fadeInUp {
    from {
        opacity: 0;
        transform: translateY(30px);
    }

    to {
        opacity: 1;
        transform: translateY(0);
    }
}

/* 響應式調整 */
@media (max-width: 768px) {
    .display-4 {
        font-size: 2.5rem;
    }

    .quick-btn {
        font-size: 0.9rem;
    }
}
</style>
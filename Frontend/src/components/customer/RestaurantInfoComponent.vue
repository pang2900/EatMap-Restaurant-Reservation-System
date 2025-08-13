<script setup>
import { ref, onMounted, onUnmounted, computed } from 'vue'

import { Swiper, SwiperSlide } from 'swiper/vue'
import { Thumbs, Navigation, Pagination, EffectFade, Autoplay } from 'swiper/modules'
import 'swiper/css'
import 'swiper/css/thumbs'
import 'swiper/css/navigation'
import 'swiper/css/pagination'
import 'swiper/css/effect-fade'

const thumbsSwiper = ref(null)

const onThumbsSwiper = (swiper) => {
    thumbsSwiper.value = swiper
}

const policyImg = ref('/src/assets/restaurantPolicy/')

const props = defineProps({
    restaurant: {
        type: Object,
        required: true
    },
    isLoading: {
        type: Boolean,
        default: false
    },
    errorMsg: {
        type: String,
        default: ''
    }
})

// 是否展開營業時間區塊
const isExpanded = ref(false)
// 切換展開狀態
const iconClass = computed(() =>
    isExpanded.value ? 'bi bi-caret-up-fill' : 'bi bi-caret-down-fill'
)

const toggleCollapse = () => {
    const collapseTarget = document.getElementById('collapseOne')
    const collapseInstance = bootstrap.Collapse.getOrCreateInstance(collapseTarget)
    collapseInstance.toggle()
}

// 計算總圖片數組
const allImages = computed(() => {
    if (!props.restaurant.imageUrl) return []
    const images = [props.restaurant.imageUrl]
    if (props.restaurant.otherImageUrls) {
        images.push(...props.restaurant.otherImageUrls)
    }
    return images
})

onMounted(() => {
    const collapseTarget = document.getElementById('collapseOne')

    const onShown = () => { isExpanded.value = true }
    const onHidden = () => { isExpanded.value = false }

    collapseTarget?.addEventListener('shown.bs.collapse', onShown)
    collapseTarget?.addEventListener('hidden.bs.collapse', onHidden)

    onUnmounted(() => {
        collapseTarget?.removeEventListener('shown.bs.collapse', onShown)
        collapseTarget?.removeEventListener('hidden.bs.collapse', onHidden)
    })
})

const openMap = () => {
    const address = encodeURIComponent(props.restaurant.address);
    window.open(`https://www.google.com/maps/search/${address}`, '_blank');
};
</script>

<template>
    <!-- 餐廳圖片與基本資料 -->
    <div v-if="isLoading" class="loading-message">資料載入中...</div>
    <div v-else-if="errorMsg" class="error-message">{{ errorMsg }}</div>
    <div v-else-if="restaurant.restaurantId" id="top" class="detail-hero container">
        <div class="row mb-4">
            <!-- 改進的 Swiper 區域 -->
            <div class="col-12 p-0">
                <div class="swiper-container">
                    <!-- 主圖輪播 -->
                    <swiper :modules="[Thumbs, Navigation, Pagination, EffectFade, Autoplay]"
                        :thumbs="{ swiper: thumbsSwiper }" :navigation="{
                            nextEl: '.swiper-button-next-custom',
                            prevEl: '.swiper-button-prev-custom'
                        }" :pagination="{
                            el: '.swiper-pagination-custom',
                            type: 'bullets',
                            clickable: true
                        }" :effect="'fade'" :autoplay="{
                            delay: 5000,
                            disableOnInteraction: false,
                            pauseOnMouseEnter: true
                        }" :loop="allImages.length > 1" class="main-swiper">
                        <swiper-slide v-for="(img, index) in allImages" :key="index">
                            <div class="image-container">
                                <img :src="img" class="main-image" :alt="`${restaurant.name} - 圖片 ${index + 1}`" />
                                <div class="image-overlay">
                                    <div class="image-counter">
                                        {{ index + 1 }} / {{ allImages.length }}
                                    </div>
                                </div>
                            </div>
                        </swiper-slide>

                        <!-- 自定義導航按鈕 -->
                        <div class="swiper-button-prev-custom">
                            <i class="bi bi-chevron-left"></i>
                        </div>
                        <div class="swiper-button-next-custom">
                            <i class="bi bi-chevron-right"></i>
                        </div>

                        <!-- 自定義分頁器 -->
                        <div class="swiper-pagination-custom"></div>
                    </swiper>

                    <!-- 縮圖輪播 -->
                    <swiper v-if="allImages.length > 1" :modules="[Thumbs]" class="thumbs-swiper" :slides-per-view="5"
                        :space-between="0" :breakpoints="{
                            320: { slidesPerView: 3, spaceBetween: 0 },
                            640: { slidesPerView: 4, spaceBetween: 0 },
                            768: { slidesPerView: 5, spaceBetween: 0 },
                            1024: { slidesPerView: 6, spaceBetween: 0 }
                        }" @swiper="onThumbsSwiper" :watch-slides-progress="true">
                        <swiper-slide v-for="(img, index) in allImages" :key="index">
                            <div class="thumb-container">
                                <img :src="img" class="thumb-image" :alt="`縮圖 ${index + 1}`" />
                                <div class="thumb-overlay"></div>
                            </div>
                        </swiper-slide>
                    </swiper>
                </div>
            </div>

            <div class="m-3">
                <h2 class="fw-bold">{{ restaurant.name }}</h2>
                <div class="d-flex align-items-center flex-wrap mb-2">
                    <!-- 評分Component -->
                    <span class="me-2">{{ restaurant.sumOfRatings }}⭐</span>
                    <span class="text-muted me-2">({{ restaurant.commentCount }} 則評論)</span>
                    <strong class="badge bg-warning rounded-pill"><em class="me-2 ms-2">{{ restaurant.averageCost
                            }}</em></strong>
                    <!-- ------------ -->
                    <span v-for="tag in restaurant.categories" :key="tag" class="badge bg-primary ms-2">
                        {{ tag }}
                    </span>
                </div>
            </div>
            <div class="col-lg-8">
                <p class="text-muted rounded-2 border p-3">{{ restaurant.description }}</p>
                <h4>餐廳規則</h4>
                <div class="rounded-2 mb-3 row ms-0 me-0 text-center">
                    <div class="border rounded col-3" v-for="policy in restaurant.policies">
                        <img :src="policyImg + policy.policyPhoto" :alt="policy.policyDescription" class="w-25">
                        <br>
                        <small>{{ policy.policyName }}</small>
                    </div>
                </div>
            </div>
            <div class="col-lg-4">
                <ul class="list-group">
                    <li class="list-group-item">
                        <strong>地址：</strong>{{ restaurant.address }}
                        <button class="btn btn-link btn-sm p-0 ms-2" @click="openMap">
                            <i class="bi bi-map"></i> 查看地圖
                        </button>
                    </li>
                    <li class="list-group-item"><strong>電話：</strong>{{ restaurant.phone }}</li>
                    <li class="list-group-item">
                        <p class="accordion-header" id="headingOne">
                            <button class="accordion-button" type="button" @click="toggleCollapse" aria-expanded="true"
                                aria-controls="collapseOne">
                                <strong class="d-flex justify-content-between align-items-center w-100">營業時間:<i
                                        :class="iconClass"></i></strong>
                            </button>
                        </p>
                        <div id="collapseOne" class="accordion-collapse collapse" aria-labelledby="headingOne">
                            <div class="accordion-body pt-2 row">
                                <div v-for="(slots, day) in restaurant.openHours" class="mb-1 w-50">
                                    <p class="fw-bold mb-0">{{ day }}</p>
                                    <template
                                        v-if="slots.length === 0 || slots.every(slot => slot.openTime === null && slot.closeTime === null)">
                                        <span>公休</span>
                                    </template>
                                    <template v-else>
                                        <span v-for="slot in slots">
                                            {{ slot.openTime }} - {{ slot.closeTime }} <br>
                                        </span>
                                    </template>
                                </div>
                            </div>
                        </div>
                    </li>
                </ul>
            </div>
        </div>
    </div>
</template>

<style lang="css" scoped>
.detail-hero-img {
    width: 100%;
    height: 320px;
    object-fit: cover;
}

.detail-hero {
    max-width: 1000px;
    margin: 0 auto;
    background: #fff;
    box-shadow: 0 4px 24px rgba(0, 0, 0, 0.08);
    padding-bottom: 1px;
}

.loading-message,
.error-message,
.no-restaurant-found {
    text-align: center;
    padding: 32px;
    font-size: 18px;
    color: #555;
}

.error-message {
    color: red;
}

/* 新增的 Swiper 樣式 */
.swiper-container {
    position: relative;
    background: #f8f9fa;
    overflow: hidden;
    box-shadow: 0 8px 32px rgba(0, 0, 0, 0.12);
}

.main-swiper {
    width: 100%;
    height: 450px;
    border-radius: 16px 16px 0 0;
}

.image-container {
    position: relative;
    width: 100%;
    height: 100%;
    overflow: hidden;
}

.main-image {
    width: 100%;
    height: 100%;
    object-fit: cover;
    transition: transform 0.6s ease;
}

.main-image:hover {
    transform: scale(1.05);
}

.image-overlay {
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: linear-gradient(to bottom, transparent 60%, rgba(0, 0, 0, 0.3));
    pointer-events: none;
}

.image-counter {
    position: absolute;
    bottom: 20px;
    right: 20px;
    background: rgba(0, 0, 0, 0.7);
    color: white;
    padding: 8px 16px;
    border-radius: 20px;
    font-size: 14px;
    font-weight: 500;
    backdrop-filter: blur(10px);
}

/* 自定義導航按鈕 */
.swiper-button-prev-custom,
.swiper-button-next-custom {
    position: absolute;
    top: 50%;
    transform: translateY(-50%);
    width: 48px;
    height: 48px;
    background: rgba(255, 255, 255, 0.9);
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    z-index: 10;
    transition: all 0.3s ease;
    backdrop-filter: blur(10px);
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.swiper-button-prev-custom i,
.swiper-button-next-custom i {
    font-size: 20px;
    color: #333;
}

.swiper-button-prev-custom:hover,
.swiper-button-next-custom:hover {
    background: rgba(255, 255, 255, 1);
    transform: translateY(-50%) scale(1.1);
}

.swiper-button-prev-custom.swiper-button-disabled,
.swiper-button-next-custom.swiper-button-disabled {
    opacity: 0.3;
    cursor: not-allowed;
}

.swiper-button-prev-custom {
    left: 20px;
}

.swiper-button-next-custom {
    right: 20px;
}

/* 自定義分頁器 */
.swiper-pagination-custom {
    position: absolute;
    bottom: 20px;
    left: 52%;
    transform: translateX(-50%);
    display: flex;
    gap: 8px;
    z-index: 10;
}

.swiper-pagination-custom .swiper-pagination-bullet {
    width: 12px;
    height: 12px;
    background: rgba(255, 255, 255, 0.5);
    border-radius: 50%;
    transition: all 0.3s ease;
    cursor: pointer;
    opacity: 1;
}

.swiper-pagination-custom .swiper-pagination-bullet-active {
    background: #fff;
    transform: scale(1.2);
}

/* 縮圖輪播 */
.thumbs-swiper {
    height: 100px;
    margin-top: 0;
    padding: 0;
}

.thumb-container {
    position: relative;
    width: 100%;
    height: 100px;
    border-radius: 0;
    overflow: hidden;
    cursor: pointer;
}

.thumb-image {
    width: 100%;
    height: 100%;
    object-fit: cover;
    transition: all 0.3s ease;
}

.thumb-overlay {
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: rgba(0, 0, 0, 0.3);
    transition: all 0.3s ease;
}

.thumb-container:hover .thumb-image {
    transform: scale(1.1);
}

.thumb-container:hover .thumb-overlay {
    background: rgba(0, 0, 0, 0.1);
}

.thumbs-swiper .swiper-slide-thumb-active .thumb-container {
    box-shadow: 0 0 0 3px #007bff;
}

.thumbs-swiper .swiper-slide-thumb-active .thumb-overlay {
    background: transparent;
}

/* 響應式設計 */
@media (max-width: 768px) {
    .main-swiper {
        height: 300px;
    }

    .swiper-button-prev-custom,
    .swiper-button-next-custom {
        width: 40px;
        height: 40px;
    }

    .swiper-button-prev-custom i,
    .swiper-button-next-custom i {
        font-size: 16px;
    }

    .thumbs-swiper {
        height: 80px;
    }

    .thumb-container {
        height: 80px;
    }
}

@media (max-width: 480px) {
    .main-swiper {
        height: 250px;
        border-radius: 12px 12px 0 0;
    }

    .swiper-container {
        border-radius: 12px;
    }
}
</style>
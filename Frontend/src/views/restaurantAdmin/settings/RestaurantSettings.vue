<script setup>
import { ref, onMounted, toRaw, watch, computed } from 'vue';
import { useRestaurantStore } from '@/stores/restaurant';
import { uploadRestaurantImage, deleteRestaurantImage, saveOpenHours, updateServiceMode, fetchAllCategoryDetails, updateCategories, fetchAllPolicy, updatePolicices, updateRestaurantDescription } from '@/api/restaurant';
import Modal from '@/components/restaurantAdmin/restaurant-setting/Modal.vue'
import ImageGalleryComponent from '@/components/restaurantAdmin/restaurant-setting/ImageGalleryComponent.vue';

const policyImg = ref('/src/assets/restaurantPolicy/')

const restaurantStore = useRestaurantStore();

const selectedMode = ref('')
const selectedCategory = ref([])
const showCategoryModal = ref(false)
const categories = ref([])

const showRulesModal = ref(false)
const AllPolicy = ref([])
const selectedRules = ref([])

// 餐廳敘述相關狀態
const isEditingDescription = ref(false)
const tempDescription = ref('')

// 其他操作方法
const openMap = () => {
  const address = encodeURIComponent(restaurantStore.myRestaurant.address);
  window.open(`https://www.google.com/maps/search/${address}`, '_blank');
};

const fileInput = ref(null)
let isPrimary = ref(null);

const uploadGalleryImages = () => {
  // 上傳圖片庫的邏輯
  console.log('Upload gallery images');
  isPrimary.value = false;
  if (fileInput.value) {
    fileInput.value.click()
  }
};

function uploadMainImage() {
  // 上傳主圖的邏輯
  console.log('Upload main image');
  isPrimary.value = true;
  if (fileInput.value) {
    fileInput.value.click()
  }
}

async function deleteGalleryImages(imageData) {
  try {
    const response = await deleteRestaurantImage(restaurantStore.myRestaurant.restaurantId, imageData.photoId
    );

    // 假設後端成功會回傳 200 或某個 success flag
    if (response.status === 200 || response.data.success) {
      restaurantStore.myRestaurant.otherImageUrl = restaurantStore.myRestaurant.otherImageUrl.filter(
        img => img.photoId !== imageData.photoId
      );
      console.log("圖片刪除成功");
    } else {
      console.warn("後端回傳失敗，未更新圖片列表");
    }
  } catch (error) {
    console.error("刪除圖片失敗：", error.response?.data?.message || error.message);
  }
}

async function handleFileChange(event) {
  const input = event.target
  if (input.files && input.files[0]) {
    const file = input.files[0]
    const extension = file.name.split('.').pop().toLowerCase()
    const allowedExtensions = ['jpg', 'jpeg', 'png']
    const allowedTypes = ['image/jpeg', 'image/png']

    if (!allowedExtensions.includes(extension) || !allowedTypes.includes(file.type)) {
      alert('只支援 JPG 或 PNG 格式的圖片')
      return
    }

    // 上傳
    const formData = new FormData()
    formData.append('image', file)
    formData.append('isPrimary', isPrimary.value)

    // post img to backend
    const response = await uploadRestaurantImage(restaurantStore.myRestaurant.restaurantId, formData);
    const newImageId = response.data.photoId
    const newImageUrl = response.data.imageUrl + '?t=' + new Date().getTime();
    // 預覽
    if (isPrimary.value === true) {
      restaurantStore.myRestaurant.primaryImageUrl = newImageUrl
    } else {
      restaurantStore.myRestaurant.otherImageUrl.push({ "photoId": newImageId, "photoUrl": newImageUrl })
    }
  }
}

// 組件掛載時載入餐廳資料
onMounted(async () => {
  await restaurantStore.fetchMyRestaurant();

  // 取出所有類別
  const AllCategories = await fetchAllCategoryDetails();
  categories.value = AllCategories.data; // 類別陣列 { categoryId : value , categoryName : 'string' }

  // 取出所有規則
  const Policy = await fetchAllPolicy();
  AllPolicy.value = Policy.data
});

const isEditing = ref(false)

const addTimeSlot = (slots) => {
  slots.push({ start: '', end: '' })
}

const removeTimeSlot = (slots, index) => {
  slots.splice(index, 1)
}

const toggleEditMode = () => {
  isEditing.value = !isEditing.value

  if (!isEditing.value) {
    cleanOpenHours()
    console.log('儲存營業時間:', restaurantStore.myRestaurant.openHours)
    // 這裡可以呼叫 API 儲存資料
    saveOpenHours(restaurantStore.myRestaurant.restaurantId, restaurantStore.myRestaurant.openHours)
  }
}

const cleanOpenHours = () => {
  const raw = restaurantStore.myRestaurant.openHours
  const cleaned = raw.map(day => ({
    ...day,
    slots: day.slots.filter(slot =>
      slot.openTime &&
      slot.closeTime &&
      slot.openTime.trim() !== '' &&
      slot.closeTime.trim() !== '' &&
      slot.openTime !== slot.closeTime
    )
  }))

  restaurantStore.myRestaurant.openHours = cleaned
}

const showModal = ref(false)

const saveMode = async () => {
  showModal.value = false
  const ServiceModeResponse = await updateServiceMode(restaurantStore.myRestaurant.restaurantId, selectedMode.value)
  restaurantStore.myRestaurant.serviceMode = ServiceModeResponse.data.data.serviceMode;
}

const addSelectedCategory = (category) => {
  if (!restaurantStore.myRestaurant.categories.some(c => c.categoryId == category.categoryId) && !selectedCategory.value.some(c => c.categoryId == category.categoryId)) {
    selectedCategory.value.push(category);
  } else {
    const index = selectedCategory.value.findIndex(c => c.categoryId === category.categoryId);
    console.log('ind', index)
    selectedCategory.value.splice(index, 1)
  }
}

const saveCategory = async () => {
  const cleanList = selectedCategory.value.map(item => toRaw(item));

  restaurantStore.myRestaurant.categories.push(...cleanList);
  showCategoryModal.value = false

  await updateCategorys();
}

const deleteCategories = async (index) => {
  restaurantStore.myRestaurant.categories.splice(index, 1);
  await updateCategorys();
}

async function updateCategorys() {
  const categorIds = restaurantStore.myRestaurant.categories.map(c => c.categoryId)

  await updateCategories(restaurantStore.myRestaurant.restaurantId, categorIds);
}

// CategoryModal關閉時會清空 selectedCategory.value
watch(showCategoryModal, (newVal) => {
  if (!newVal) {
    selectedCategory.value = [];
  }
});

const validateTime = (slot) => {
  if (!slot.openTime || !slot.closeTime) {
    slot.errorMessage = "";
    return;
  }

  const [openHour, openMin] = slot.openTime.split(":").map(Number);
  const [closeHour, closeMin] = slot.closeTime.split(":").map(Number);

  const openTotal = openHour * 60 + openMin;
  const closeTotal = closeHour * 60 + closeMin;

  const duration = closeTotal >= openTotal
    ? closeTotal - openTotal
    : 1440 - openTotal + closeTotal; // 跨夜情境

  if (duration <= 0 || duration > 720) {
    slot.errorMessage = "結束時間不能早於開始時間，或跨夜時間過長";
    slot.closeTime = "";
  } else {
    slot.errorMessage = "";
  }
};

// 規則選擇區塊
const selectedRulesText = computed(() => {
  const selectedPolicies = selectedRules.value
    .map(id => AllPolicy.value.find(p => p.policyId === id))
  return selectedPolicies
    .map((p, index) => `${index + 1}. ${p.policyName}`)
    .join('、')
})

// 計算屬性
const hasSelectedRules = computed(() => selectedRules.value.length > 0)

// 監看RulesModal區塊的開關
watch(showRulesModal, (newVal) => {
  if (!newVal) {
    selectedRules.value = [];
  }
});

// 方法
const saveRules = () => {
  console.log('已選擇的規則:', selectedRules.value)
  console.log('規則文字:', selectedRulesText.value)

  updatePolicices(restaurantStore.myRestaurant.restaurantId, selectedRules.value)

  restaurantStore.myRestaurant.policies = AllPolicy.value
    .filter(p => selectedRules.value.includes(p.policyId))

  showRulesModal.value = false
}

const openRulesModal = () => {
  showRulesModal.value = true

  selectedRules.value = toRaw(restaurantStore.myRestaurant.policies)
    .map(p => p.policyId)
}

const closeRulesModal = () => {
  showRulesModal.value = false
}

const clearSelectedRules = () => {
  selectedRules.value = toRaw(restaurantStore.myRestaurant.policies)
    .map(p => p.policyId)
}

// 餐廳敘述編輯功能
const toggleDescriptionEdit = () => {
  if (isEditingDescription.value) {
    // 儲存敘述
    saveDescription()
  } else {
    // 進入編輯模式
    tempDescription.value = restaurantStore.myRestaurant?.description || ''
    isEditingDescription.value = true
  }
}

const cancelDescriptionEdit = () => {
  isEditingDescription.value = false
  tempDescription.value = ''
}

const saveDescription = async () => {
  try {
    // 呼叫 API 更新餐廳敘述
    await updateRestaurantDescription(restaurantStore.myRestaurant.restaurantId, tempDescription.value)

    // 更新 store 中的資料
    restaurantStore.myRestaurant.description = tempDescription.value

    // 退出編輯模式
    isEditingDescription.value = false
    tempDescription.value = ''

    console.log('餐廳敘述已更新')
  } catch (error) {
    console.error('更新餐廳敘述失敗：', error.response?.data?.message || error.message)
    alert('更新失敗，請稍後再試')
  }
}
</script>

<template>
  <div class="container-fluid">
    <!-- 頂部標題區 -->
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h4 class="mb-1 fw-bold text-dark">基本設定</h4>
        <p class="text-muted mb-0 small">管理您的餐廳基本資訊與設定</p>
      </div>
    </div>

    <div class="row g-4">
      <!-- 左側資訊卡片 -->
      <div class="col-xl-8">
        <div class="row g-4">
          <!-- 餐廳基本資訊卡片 -->
          <div class="col-12">
            <div class="card border-0 shadow-sm h-100">
              <div class="card-body p-4">
                <div class="d-flex justify-content-between align-items-start mb-4">
                  <div>
                    <h5 class="fw-bold mb-1">{{ restaurantStore.myRestaurant?.name || '餐廳名稱' }}</h5>
                    <div class="d-flex align-items-center gap-2">
                      <span :class="[
                        'badge px-2 py-1',
                        restaurantStore.isRestaurantActive ? 'bg-success bg-opacity-10 text-success' : 'bg-danger bg-opacity-10 text-danger'
                      ]">
                        <i :class="[
                          'bi me-1',
                          restaurantStore.isRestaurantActive ? 'bi-check-circle-fill' : 'bi-x-circle-fill'
                        ]"></i>
                        {{ restaurantStore.isRestaurantActive ? '已公開' : '未公開' }}
                      </span>
                      <small class="text-muted">ID: #{{ restaurantStore.myRestaurant?.restaurantId || 'N/A' }}</small>
                    </div>
                  </div>
                </div>

                <div class="row g-4">
                  <div class="col-md-6">
                    <div class="d-flex align-items-start gap-3">
                      <div class="bg-primary bg-opacity-10 rounded p-2">
                        <i class="bi bi-person-fill text-primary"></i>
                      </div>
                      <div>
                        <p class="text-muted mb-1 small">擁有者</p>
                        <p class="mb-0 fw-medium">{{ restaurantStore.myRestaurant?.ownerName || '未設定' }}</p>
                      </div>
                    </div>
                  </div>

                  <div class="col-md-6">
                    <div class="d-flex align-items-start gap-3">
                      <div class="bg-success bg-opacity-10 rounded p-2">
                        <i class="bi bi-telephone-fill text-success"></i>
                      </div>
                      <div>
                        <p class="text-muted mb-1 small">餐廳電話</p>
                        <p class="mb-0 fw-medium">{{ restaurantStore.myRestaurant?.phone || '未設定' }}</p>
                      </div>
                    </div>
                  </div>

                  <div class="col-12">
                    <div class="d-flex align-items-start gap-3">
                      <div class="bg-danger bg-opacity-10 rounded p-2">
                        <i class="bi bi-geo-alt-fill text-danger"></i>
                      </div>
                      <div class="flex-grow-1">
                        <p class="text-muted mb-1 small">地址</p>
                        <div class="d-flex align-items-center gap-2">
                          <p class="mb-0 fw-medium flex-grow-1">{{ restaurantStore.myRestaurant?.address || '未設定' }}</p>
                          <button class="btn btn-outline-primary btn-sm" @click="openMap">
                            <i class="bi bi-map me-1"></i>查看地圖
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                  <!-- 餐廳敘述區塊 -->
                  <div class="col-12">
                    <div class="d-flex align-items-start gap-3">
                      <div class="bg-info bg-opacity-10 rounded p-2">
                        <i class="bi bi-file-text-fill text-info"></i>
                      </div>
                      <div class="flex-grow-1">
                        <div class="d-flex justify-content-between align-items-center mb-1">
                          <p class="text-muted mb-1 small">餐廳敘述</p>
                          <div class="d-flex gap-2">
                            <button v-if="isEditingDescription" class="btn btn-outline-secondary btn-sm"
                              @click="cancelDescriptionEdit">
                              <i class="bi bi-x-lg me-1"></i>取消
                            </button>
                            <button class="btn btn-outline-primary btn-sm" @click="toggleDescriptionEdit">
                              <i :class="isEditingDescription ? 'bi bi-check-lg' : 'bi bi-pencil'"></i>
                              {{ isEditingDescription ? '儲存' : '編輯' }}
                            </button>
                          </div>
                        </div>

                        <!-- 顯示模式 -->
                        <div v-if="!isEditingDescription">
                          <p v-if="restaurantStore.myRestaurant?.description"
                            class="mb-0 fw-medium text-break border rounded bg-light p-1 me-5"
                            style="line-height: 1.6; white-space: pre-line;">
                            {{ restaurantStore.myRestaurant.description }}
                          </p>
                          <p v-else class="mb-0 text-muted">
                            <i class="bi bi-info-circle me-1"></i>尚未設定餐廳敘述
                          </p>
                        </div>

                        <!-- 編輯模式 -->
                        <div v-else>
                          <textarea v-model="tempDescription" class="form-control" rows="4"
                            placeholder="請輸入餐廳的詳細介紹，讓客人更了解您的特色與服務..." maxlength="500"
                            style="resize: vertical; min-height: 100px;">
                          </textarea>
                          <div class="d-flex justify-content-between align-items-center mt-2">
                            <small class="text-muted">
                              <i class="bi bi-info-circle me-1"></i>最多 500 字
                            </small>
                            <small class="text-muted">
                              {{ tempDescription.length }}/500
                            </small>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 餐廳類別卡片 -->
          <div class="col-12">
            <div class="card border-0 shadow-sm h-100">
              <div class="card-body p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                  <h6 class="fw-bold mb-0">餐廳類別</h6>
                  <button class="btn btn-outline-primary btn-sm" @click="showCategoryModal = true">
                    <i class="bi bi-pencil me-1"></i>編輯
                  </button>
                </div>

                <div class="d-flex align-items-center gap-3">
                  <div class="d-flex align-items-center gap-2">
                    <div class="bg-warning bg-opacity-10 rounded p-2">
                      <i class="text-warning bi-shop"></i>
                    </div>
                    <div v-if="restaurantStore.myRestaurant?.categories.length > 0"
                      v-for="(category, index) in restaurantStore.myRestaurant.categories">
                      <div>
                        <span class="fw-medium position-relative badge rounded-pill bg-info text-dark">
                          {{ category.categoryName }}
                          <span
                            class="position-absolute top-0 start-100 translate-middle border border-light rounded-circle">
                            <button class="text-danger" @click="deleteCategories(index)">x</button>
                          </span>
                        </span>
                      </div>
                    </div>
                    <div v-else class="text-muted">
                      <i class="bi bi-question-circle me-2"></i>尚未設定餐廳類別
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 內用規則卡片 -->
          <div class="col-12">
            <div class="card border-0 shadow-sm h-100">
              <div class="card-body p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                  <h6 class="fw-bold mb-0">內用規則</h6>
                  <button class="btn btn-outline-primary btn-sm" @click="openRulesModal">
                    <i class="bi bi-pencil me-1"></i>編輯
                  </button>
                </div>

                <div class="p-1">
                  <div v-if="restaurantStore.myRestaurant?.policies?.length"
                    class="d-flex flex-wrap gap-3 align-items-center">
                    <div v-for="policy in restaurantStore.myRestaurant.policies" :key="policy.policyId"
                      class="text-muted text-center" style="white-space: pre-line;">
                      <img :src="policyImg + policy.policyPhoto" :alt="policy.policyDescription"
                        class="policyImg rounded border border-2">
                      <small class="ms-1">{{ policy.policyName }}</small>
                    </div>
                  </div>

                  <div v-else class="text-muted text-center py-2">
                    <i class="bi bi-info-circle me-2"></i>尚未設定內用規則
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 營業模式卡片 -->
          <div class="col-12">
            <div class="card border-0 shadow-sm h-100">
              <div class="card-body p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                  <h6 class="fw-bold mb-0">營業模式</h6>
                  <button class="btn btn-outline-primary btn-sm" @click="showModal = true">
                    <i class="bi bi-pencil me-1"></i>編輯
                  </button>
                </div>

                <div class="d-flex flex-wrap gap-2">
                  <span
                    v-if="restaurantStore.myRestaurant?.serviceMode === '訂位' || restaurantStore.myRestaurant?.serviceMode === '訂位及自取'"
                    class="badge bg-primary bg-opacity-10 text-primary px-3 py-2">
                    <i class="bi bi-calendar-check me-1"></i>開放訂位
                  </span>
                  <span
                    v-if="restaurantStore.myRestaurant?.serviceMode === '自取' || restaurantStore.myRestaurant?.serviceMode === '訂位及自取'"
                    class="badge bg-info bg-opacity-10 text-info px-3 py-2">
                    <i class="bi bi-bag-check me-1"></i>提供外帶
                  </span>
                  <span
                    v-if="!restaurantStore.myRestaurant?.serviceMode || restaurantStore.myRestaurant?.serviceMode === ''"
                    class="badge bg-secondary bg-opacity-10 text-secondary px-3 py-2">
                    <i class="bi bi-question-circle me-1"></i>未設定營業模式
                  </span>
                </div>
              </div>
            </div>
          </div>

          <!-- 餐廳圖片卡片 -->
          <div class="col-12">
            <div class="card border-0 shadow-sm h-100">
              <div class="card-body p-4">
                <h6 class="fw-bold mb-3">餐廳圖片</h6>

                <div class="row g-3">
                  <!-- 主要圖片 -->
                  <div class="col-md-6">
                    <div class="position-relative">
                      <div v-if="restaurantStore.myRestaurant?.primaryImageUrl"
                        class="position-relative rounded overflow-hidden">
                        <img :src="restaurantStore.myRestaurant.primaryImageUrl" class="w-100"
                          style="height: 200px; object-fit: cover;" alt="餐廳主圖">
                        <div class="position-absolute top-0 start-0 m-2">
                          <span class="badge bg-dark bg-opacity-75">主要圖片</span>
                        </div>
                        <div class="position-absolute top-0 end-0 m-2">
                          <button class="btn btn-primary btn-sm" @click="uploadMainImage">
                            <i class="bi bi-upload"></i>
                          </button>
                        </div>
                      </div>
                      <div v-else class="d-flex align-items-center justify-content-center bg-light rounded"
                        style="height: 200px;">
                        <div class="text-center text-muted">
                          <i class="bi bi-image display-6 mb-2"></i>
                          <p class="mb-2 small">尚未上傳主要圖片</p>
                          <button class="btn btn-outline-primary btn-sm" @click="uploadMainImage">
                            <i class="bi bi-upload me-1"></i>上傳圖片
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>

                  <!-- 其他圖片 -->
                  <div class="col-md-6">
                    <div class="row g-2 h-100"
                      v-if="restaurantStore.myRestaurant?.otherImageUrl && restaurantStore.myRestaurant.otherImageUrl.length > 0">
                      <ImageGalleryComponent :images="restaurantStore.myRestaurant.otherImageUrl"
                        @upload="uploadGalleryImages" @delete="deleteGalleryImages">
                      </ImageGalleryComponent>
                    </div>
                    <div v-else class="d-flex align-items-center justify-content-center bg-light rounded h-100"
                      style="min-height: 200px;">
                      <div class="text-center text-muted">
                        <i class="bi bi-images display-6 mb-2"></i>
                        <p class="mb-2 small">尚未上傳其他圖片</p>
                        <button class="btn btn-outline-secondary btn-sm" @click="uploadGalleryImages">
                          <i class="bi bi-plus-lg me-1"></i>新增圖片
                        </button>
                      </div>
                    </div>
                  </div>
                </div>

                <input type="file" accept=".jpg,.jpeg,.png" ref="fileInput" @change="handleFileChange" hidden />
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 右側營業時間卡片 -->
      <div class="col-xl-4">
        <div class="card border-0 shadow-sm h-100">
          <div class="card-body p-4">
            <div class="d-flex justify-content-between align-items-center mb-3">
              <h6 class="fw-bold mb-0">營業時間</h6>
              <button @click="toggleEditMode" class="btn btn-outline-primary btn-sm">
                <i class="bi bi-pencil me-1"></i>{{ isEditing ? '儲存' : '編輯' }}
              </button>
            </div>

            <div v-if="restaurantStore.myRestaurant?.openHours" class="space-y-2">
              <div v-for="day in restaurantStore.myRestaurant.openHours" :key="day.dayName"
                class="border-bottom pb-2 mb-2 last:border-0">
                <!-- 顯示模式 -->
                <div v-if="!isEditing" class="d-flex justify-content-between align-items-center">
                  <span class="fw-medium text-muted small">{{ day.dayName }}</span>
                  <div class="text-end">
                    <div v-if="day.slots.length === 0" class="text-danger small">公休</div>
                    <div v-else>
                      <div v-for="slot in day.slots" :key="slot" class="text-success small">
                        {{ slot.openTime }}-{{ slot.closeTime }}
                      </div>
                    </div>
                  </div>
                </div>

                <!-- 編輯模式 -->
                <div v-else>
                  <div class="d-flex justify-content-between align-items-center mb-2">
                    <span class="fw-medium text-muted small">{{ day.dayName }}</span>
                    <button @click="addTimeSlot(day.slots)" class="btn btn-outline-success btn-sm py-0 px-2">
                      <i class="bi bi-plus"></i>
                    </button>
                  </div>

                  <div v-if="day.slots.length === 0" class="text-center py-2">
                    <span class="text-muted small">公休</span>
                  </div>

                  <div v-else class="space-y-1">
                    <div v-for="(slot, index) in day.slots" :key="index"
                      class="align-items-center mb-2 p-0 container-fluid">
                      <div class="row">
                        <div class="col-4 p-0">
                          <input v-model="slot.openTime" type="time" class="form-control form-control-sm"
                            @input="validateTime(slot)">
                        </div>
                        <div class="col-1">
                          <span class="text-muted">-</span>
                        </div>
                        <div class="col-4 p-0">
                          <input v-model="slot.closeTime" type="time" class="form-control form-control-sm"
                            :disabled="!slot.openTime" @input="validateTime(slot)">
                        </div>
                        <div class="col-3">
                          <button @click=" removeTimeSlot(day.slots, index)"
                            class="btn btn-outline-danger btn-sm py-0 px-2">
                            <i class="bi bi-trash"></i>
                          </button>
                        </div>
                      </div>
                      <small v-if="slot.errorMessage" class="text-danger d-block mt-1">
                        {{ slot.errorMessage }}
                      </small>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div v-else class="text-center py-4">
              <i class="bi bi-clock text-muted display-6 mb-2"></i>
              <p class="text-muted small mb-0">營業時間區塊顯示中。。。</p>
            </div>
          </div>
        </div>
      </div>
    </div>

    <Modal v-if="showModal" @close="showModal = false">
      <template #header>
        <div class="modal-header border-bottom-0 pb-0">
          <h5 class="modal-title fw-bold text-primary d-flex align-items-center">
            <div class="bg-primary bg-gradient rounded-circle p-1 me-2">
              <i class="bi bi-gear-fill text-white" style="font-size: 0.8rem;"></i>
            </div>
            設定營業模式
          </h5>
        </div>
      </template>

      <template #body>
        <div class="modal-body pt-1">
          <p class="text-muted mb-2">
            <i class="bi bi-info-circle me-1"></i>
            請選擇您的餐廳營業模式，可隨時調整變更
          </p>

          <div class="row g-2 mb-3">
            <!-- 訂位模式 -->
            <div class="col-12">
              <div class="card border-0 shadow-sm h-100 position-relative overflow-hidden"
                :class="selectedMode === '訂位' ? 'bg-primary bg-gradient text-white' : 'bg-light'"
                style="cursor: pointer; transition: all 0.3s ease;" @click="selectedMode = '訂位'">
                <div class="card-body p-2">
                  <div class="d-flex align-items-center">
                    <div class="rounded-circle p-2 me-2"
                      :class="selectedMode === '訂位' ? 'bg-white bg-opacity-25' : 'bg-primary bg-opacity-10'">
                      <i class="bi bi-calendar-check" :class="selectedMode === '訂位' ? 'text-white' : 'text-primary'"
                        style="font-size: 1rem;"></i>
                    </div>
                    <div class="flex-grow-1">
                      <h6 class="card-title mb-0 fw-bold small">開放訂位</h6>
                      <p class="card-text mb-0 opacity-75" style="font-size: 0.75rem;">
                        讓客人提前預訂座位，提升用餐體驗
                      </p>
                    </div>
                    <div class="ms-2">
                      <i class="bi bi-check-circle-fill" :class="selectedMode === '訂位' ? 'text-white' : 'text-muted'"
                        style="opacity: 0.8; font-size: 1rem;"></i>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- 自取模式 -->
            <div class="col-12">
              <div class="card border-0 shadow-sm h-100 position-relative overflow-hidden"
                :class="selectedMode === '自取' ? 'bg-info bg-gradient text-white' : 'bg-light'"
                style="cursor: pointer; transition: all 0.3s ease;" @click="selectedMode = '自取'">
                <div class="card-body p-2">
                  <div class="d-flex align-items-center">
                    <div class="rounded-circle p-2 me-2"
                      :class="selectedMode === '自取' ? 'bg-white bg-opacity-25' : 'bg-info bg-opacity-10'">
                      <i class="bi bi-bag-check" :class="selectedMode === '自取' ? 'text-white' : 'text-info'"
                        style="font-size: 1rem;"></i>
                    </div>
                    <div class="flex-grow-1">
                      <h6 class="card-title mb-0 fw-bold small">提供外帶</h6>
                      <p class="card-text mb-0 opacity-75" style="font-size: 0.75rem;">
                        方便快速取餐，適合忙碌的客人
                      </p>
                    </div>
                    <div class="ms-2">
                      <i class="bi bi-check-circle-fill" :class="selectedMode === '自取' ? 'text-white' : 'text-muted'"
                        style="opacity: 0.8; font-size: 1rem;"></i>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- 訂位及自取模式 -->
            <div class="col-12">
              <div class="card border-0 shadow-sm h-100 position-relative overflow-hidden"
                :class="selectedMode === '訂位及自取' ? 'bg-warning bg-gradient text-white' : 'bg-light'"
                style="cursor: pointer; transition: all 0.3s ease;" @click="selectedMode = '訂位及自取'">
                <div class="card-body p-2">
                  <div class="d-flex align-items-center">
                    <div class="rounded-circle p-2 me-2"
                      :class="selectedMode === '訂位及自取' ? 'bg-white bg-opacity-25' : 'bg-warning bg-opacity-10'">
                      <i class="bi bi-check2-all" :class="selectedMode === '訂位及自取' ? 'text-white' : 'text-warning'"
                        style="font-size: 1rem;"></i>
                    </div>
                    <div class="flex-grow-1">
                      <h6 class="card-title mb-0 fw-bold small">訂位 + 外帶</h6>
                      <p class="card-text mb-0 opacity-75" style="font-size: 0.75rem;">
                        同時提供兩種服務，彈性滿足不同需求
                      </p>
                    </div>
                    <div class="ms-2">
                      <div class="d-flex align-items-center">
                        <i class="bi bi-check-circle-fill"
                          :class="selectedMode === '訂位及自取' ? 'text-white' : 'text-muted'"
                          style="opacity: 0.8; font-size: 1rem;"></i>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- 提示信息 -->
          <div class="alert alert-light border-0 bg-light bg-opacity-50 py-2" role="alert">
            <i class="bi bi-lightbulb text-warning me-1"></i>
            <small class="text-muted" style="font-size: 0.75rem;">
              設定完成後，客人將可以根據您選擇的模式進行預訂或取餐
            </small>
          </div>
        </div>
      </template>

      <template #footer>
        <div class="modal-footer border-top-0 pt-0">
          <div class="d-flex gap-2 w-100">
            <button class="btn btn-outline-secondary flex-fill" style="border-radius: 8px; font-weight: 500;"
              @click="showModal = false">
              <i class="bi bi-x-lg me-1"></i>取消
            </button>
            <button class="btn btn-success flex-fill shadow-sm" style="border-radius: 8px; font-weight: 600;"
              @click="saveMode">
              <i class="bi bi-check-lg me-1"></i>儲存設定
            </button>
          </div>
        </div>
      </template>
    </Modal>

    <!-- 餐廳類別設定 Modal -->
    <Modal v-if="showCategoryModal" @close="showCategoryModal = false">
      <template #header>
        <div class="modal-header border-bottom-0 pb-0">
          <h5 class="modal-title fw-bold text-primary d-flex align-items-center">
            <div class="bg-warning bg-gradient rounded-circle p-1 me-2">
              <i class="bi bi-shop text-white" style="font-size: 0.8rem;"></i>
            </div>
            設定餐廳類別
          </h5>
        </div>
      </template>

      <template #body>
        <div class="modal-body pt-1">
          <p class="text-muted mb-3">
            <i class="bi bi-info-circle me-1"></i>
            選擇最符合您餐廳的類別，幫助客人更容易找到您
          </p>

          <div class="category-scroll-container">
            <div class="row g-2">
              <div v-for="category in categories" :key="category.categoryId" class="col-12 col-md-6">
                <div v-if="!restaurantStore.myRestaurant.categories.some(c => c.categoryId === category.categoryId)"
                  class="card border-0 shadow-sm h-100 position-relative overflow-hidden"
                  :class="selectedCategory.some(c => c.categoryId === category.categoryId) ? 'bg-warning bg-gradient text-white' : 'bg-light'"
                  style="cursor: pointer; transition: all 0.3s ease;"
                  @click="addSelectedCategory({ categoryId: category.categoryId, categoryName: category.categoryName })">
                  <div class="card-body p-2">
                    <div class="d-flex align-items-center">
                      <div class="rounded-circle p-2 me-2"
                        :class="selectedCategory.some(c => c.categoryId === category.categoryId) ? 'bg-white bg-opacity-25' : 'bg-warning bg-opacity-10'">
                      </div>
                      <div class="flex-grow-1">
                        <h6 class="card-title mb-0 fw-bold small">{{ category.categoryName }}</h6>
                      </div>
                      <div class="ms-2">
                        <i class="bi"
                          :class="selectedCategory.some(c => c.categoryId === category.categoryId) ? 'text-white bi-check-circle-fill' : 'text-muted bi-circle-fill'"
                          style="opacity: 0.8; font-size: 1rem;"></i>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </template>

      <template #footer>
        <div class="modal-footer border-top-0 pt-0">
          <div class="d-flex gap-2 w-100">
            <button class="btn btn-outline-secondary flex-fill" style="border-radius: 8px; font-weight: 500;"
              @click="showCategoryModal = false">
              <i class="bi bi-x-lg me-1"></i>取消
            </button>
            <button class="btn btn-warning flex-fill shadow-sm" style="border-radius: 8px; font-weight: 600;"
              @click="saveCategory">
              <i class="bi bi-check-lg me-1"></i>儲存設定
            </button>
          </div>
        </div>
      </template>
    </Modal>

    <!-- 內用規則設定 Modal -->
    <Modal v-if="showRulesModal" @close="closeRulesModal">
      <template #header>
        <div class="modal-header border-bottom-0 pb-0">
          <h5 class="modal-title fw-bold text-primary d-flex align-items-center">
            <div class="bg-info bg-gradient rounded-circle p-1 me-2">
              <i class="bi bi-info-circle-fill text-white" style="font-size: 0.8rem;"></i>
            </div>
            設定內用規則
          </h5>
        </div>
      </template>

      <template #body>
        <div class="modal-body pt-1">
          <div class="d-flex justify-content-between align-items-center mb-3">
            <p class="text-muted mb-0">
              <i class="bi bi-info-circle me-1"></i>
              選擇適用於餐廳的內用規則，讓客人了解用餐須知
            </p>
            <button @click="clearSelectedRules" class="btn btn-outline-secondary btn-sm">
              <i class="bi bi-arrow-clockwise me-1"></i>回復為初始
            </button>
          </div>

          <div class="mb-4">
            <label class="form-label small fw-medium mb-3">請選擇適用規則</label>

            <!-- 動態渲染規則分類 -->
            <div class="row">
              <div v-for="rules in AllPolicy" :key="rules.policyId" class="mb-3 g-2 col-6">
                <div class="form-check">
                  <input class="form-check-input" type="checkbox" v-model="selectedRules" :value="rules.policyId"
                    :id="rules.policyId">
                  <label class="form-check-label small"
                    :class="{ 'fw-bold text-decoration-line-through': selectedRules.includes(rules.policyName) }"
                    :for="rules.policyId">
                    <img :src="policyImg + rules.policyPhoto" :alt="rules.policyDescription"
                      class="policyImg rounded border border-2">
                    {{ rules.policyName }}
                  </label>
                </div>
              </div>
            </div>
          </div>

          <!-- 已選擇規則預覽 -->
          <div v-if="hasSelectedRules" class="alert alert-light border-0 bg-light bg-opacity-50 py-2 mb-3" role="alert">
            <div class="d-flex align-items-start">
              <i class="bi bi-eye text-info me-2 mt-1"></i>
              <div class="flex-grow-1">
                <div class="small fw-medium text-muted mb-1">
                  已選擇規則預覽（{{ selectedRules.length }} 項）：
                </div>
                <div class="small text-muted">
                  {{ selectedRulesText }}
                </div>
              </div>
            </div>
          </div>

          <div class="alert alert-light border-0 bg-light bg-opacity-50 py-2" role="alert">
            <i class="bi bi-lightbulb text-warning me-1"></i>
            <small class="text-muted" style="font-size: 0.75rem;">
              清楚的內用規則能幫助維持良好的用餐環境，提升客人滿意度
            </small>
          </div>
        </div>
      </template>

      <template #footer>
        <div class="modal-footer border-top-0 pt-0">
          <div class="d-flex gap-2 w-100">
            <button class="btn btn-outline-secondary flex-fill" style="border-radius: 8px; font-weight: 500;"
              @click="closeRulesModal">
              <i class="bi bi-x-lg me-1"></i>取消
            </button>
            <button class="btn btn-info flex-fill shadow-sm" style="border-radius: 8px; font-weight: 600;"
              :disabled="!hasSelectedRules" @click="saveRules">
              <i class="bi bi-check-lg me-1"></i>儲存設定 ({{ selectedRules.length }})
            </button>
          </div>
        </div>
      </template>
    </Modal>

    <!-- 無資料狀態 -->
    <div v-if="!restaurantStore.myRestaurant" class="text-center py-5">
      <div class="mb-4">
        <i class="bi bi-shop display-1 text-muted"></i>
      </div>
      <h5 class="text-muted mb-3">目前沒有餐廳資料</h5>
      <p class="text-muted mb-4">請聯繫管理員或建立您的餐廳檔案</p>
    </div>
  </div>
</template>

<style scoped>
.policyImg {
  max-width: 30px;
}

.card {
  transition: all 0.2s ease;
}

.card:hover {
  transform: translateY(-2px);
}

.border-bottom:last-child {
  border-bottom: none !important;
}

.space-y-1>*+* {
  margin-top: 0.25rem;
}

.space-y-2>*+* {
  margin-top: 0.5rem;
}

.bg-opacity-10 {
  --bs-bg-opacity: 0.1;
}

.form-control-sm {
  font-size: 0.875rem;
}

/* 類別選擇滾動容器 */
.category-scroll-container {
  max-height: 400px;
  overflow-y: auto;
  padding-right: 4px;
  /* 為滾動條留空間 */
}

/* 自定義滾動條樣式 */
.category-scroll-container::-webkit-scrollbar {
  width: 6px;
}

.category-scroll-container::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 3px;
}

.category-scroll-container::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;
}

.category-scroll-container::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}

/* 確保在滾動時內容不會被遮擋 */
.category-scroll-container .row {
  margin-right: 0;
  margin-left: 0;
}

@media (max-width: 768px) {
  .container-fluid {
    padding: 1rem;
  }

  .card-body {
    padding: 1.5rem !important;
  }
}
</style>
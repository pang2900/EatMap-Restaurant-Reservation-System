<template>
  <div class="application-form">
    <!-- 頁面標題 -->
    <div class="page-header">
      <div class="header-content">
        <h1 class="page-title">申請成為餐廳管理者</h1>
        <p class="page-description">
          填寫以下資訊來申請管理您的餐廳，我們將在收到申請後進行審核
        </p>
      </div>
      <div class="progress-indicator">
        <el-steps :active="currentStep" finish-status="success">
          <el-step title="基本資訊" />
          <el-step title="餐廳詳情" />
          <el-step title="證明文件" />
          <el-step title="確認提交" />
        </el-steps>
      </div>
    </div>

    <!-- 表單內容 -->
    <div class="form-container">
      <el-form 
        ref="formRef" 
        :model="form" 
        :rules="rules" 
        label-width="120px"
        class="application-form-content"
      >
        <!-- 步驟1: 基本資訊 -->
        <div v-show="currentStep === 0" class="form-step">
          <div class="step-header">
            <h3>申請人基本資訊</h3>
            <p>請提供您的個人基本資訊</p>
          </div>
          
          <el-form-item label="申請人姓名" prop="applicantName" required>
            <el-input 
              v-model="form.applicantName" 
              placeholder="請輸入真實姓名"
              maxlength="20"
            />
          </el-form-item>
          
          <el-form-item label="身份證號" prop="idNumber" required>
            <el-input 
              v-model="form.idNumber" 
              placeholder="請輸入身份證號碼"
              maxlength="10"
            />
          </el-form-item>
          
          <el-form-item label="聯絡電話" prop="phone" required>
            <el-input 
              v-model="form.phone" 
              placeholder="請輸入聯絡電話"
              maxlength="15"
            />
          </el-form-item>
          
          <el-form-item label="電子郵件" prop="email" required>
            <el-input 
              v-model="form.email" 
              placeholder="請輸入電子郵件"
              type="email"
            />
          </el-form-item>
          
          <el-form-item label="聯絡地址" prop="address" required>
            <el-input 
              v-model="form.address" 
              type="textarea" 
              :rows="3"
              placeholder="請輸入詳細聯絡地址"
              maxlength="200"
            />
          </el-form-item>
        </div>

        <!-- 步驟2: 餐廳詳情 -->
        <div v-show="currentStep === 1" class="form-step">
          <div class="step-header">
            <h3>餐廳基本資訊</h3>
            <p>請提供您要申請管理的餐廳詳細資訊</p>
          </div>
          
          <el-form-item label="餐廳名稱" prop="restaurantName" required>
            <el-input 
              v-model="form.restaurantName" 
              placeholder="請輸入餐廳名稱"
              maxlength="50"
            />
          </el-form-item>
          
          <el-form-item label="餐廳類型" prop="restaurantType" required>
            <el-select 
              v-model="form.restaurantType" 
              placeholder="請選擇餐廳類型"
              style="width: 100%"
            >
              <el-option 
                v-for="type in restaurantTypes" 
                :key="type.value"
                :label="type.label" 
                :value="type.value" 
              />
            </el-select>
          </el-form-item>
          
          <el-form-item label="料理類型" prop="cuisineTypes" required>
            <el-select 
              v-model="form.cuisineTypes" 
              multiple 
              placeholder="請選擇料理類型（可多選）"
              style="width: 100%"
            >
              <el-option 
                v-for="cuisine in cuisineTypes" 
                :key="cuisine.value"
                :label="cuisine.label" 
                :value="cuisine.value" 
              />
            </el-select>
          </el-form-item>
          
          <el-form-item label="餐廳地址" prop="restaurantAddress" required>
            <el-input 
              v-model="form.restaurantAddress" 
              type="textarea" 
              :rows="3"
              placeholder="請輸入餐廳詳細地址"
              maxlength="200"
            />
          </el-form-item>
          
          <el-form-item label="餐廳電話" prop="restaurantPhone" required>
            <el-input 
              v-model="form.restaurantPhone" 
              placeholder="請輸入餐廳電話"
              maxlength="15"
            />
          </el-form-item>
          
          <el-form-item label="營業時間" prop="businessHours" required>
            <div class="business-hours">
              <div class="hours-row">
                <span class="day-label">平日</span>
                <el-time-picker
                  v-model="form.weekdayHours"
                  is-range
                  range-separator="至"
                  start-placeholder="開始時間"
                  end-placeholder="結束時間"
                  format="HH:mm"
                />
              </div>
              <div class="hours-row">
                <span class="day-label">假日</span>
                <el-time-picker
                  v-model="form.weekendHours"
                  is-range
                  range-separator="至"
                  start-placeholder="開始時間"
                  end-placeholder="結束時間"
                  format="HH:mm"
                />
              </div>
            </div>
          </el-form-item>
          
          <el-form-item label="座位數量" prop="seatCount" required>
            <el-input-number 
              v-model="form.seatCount" 
              :min="1" 
              :max="500"
              placeholder="請輸入座位數量"
            />
          </el-form-item>
          
          <el-form-item label="餐廳描述" prop="description">
            <el-input 
              v-model="form.description" 
              type="textarea" 
              :rows="4"
              placeholder="請簡單描述您的餐廳特色、環境等"
              maxlength="500"
              show-word-limit
            />
          </el-form-item>
        </div>

        <!-- 步驟3: 證明文件 -->
        <div v-show="currentStep === 2" class="form-step">
          <div class="step-header">
            <h3>上傳證明文件</h3>
            <p>請上傳相關證明文件以驗證您的身份和餐廳資訊</p>
          </div>
          
          <el-form-item label="身份證明" prop="idDocument" required>
            <div class="upload-section">
              <el-upload
                ref="idUploadRef"
                :file-list="form.idDocuments"
                :on-change="(file, files) => handleFileChange('idDocuments', file, files)"
                :on-remove="(file, files) => handleFileRemove('idDocuments', file, files)"
                :before-upload="beforeUpload"
                :auto-upload="false"
                accept="image/*,.pdf"
                list-type="picture-card"
                :limit="2"
              >
                <el-icon><Plus /></el-icon>
              </el-upload>
              <div class="upload-tip">
                <p>請上傳身份證正反面或護照，支援 JPG、PNG、PDF 格式</p>
              </div>
            </div>
          </el-form-item>
          
          <el-form-item label="營業執照" prop="businessLicense" required>
            <div class="upload-section">
              <el-upload
                ref="licenseUploadRef"
                :file-list="form.businessLicenses"
                :on-change="(file, files) => handleFileChange('businessLicenses', file, files)"
                :on-remove="(file, files) => handleFileRemove('businessLicenses', file, files)"
                :before-upload="beforeUpload"
                :auto-upload="false"
                accept="image/*,.pdf"
                list-type="picture-card"
                :limit="3"
              >
                <el-icon><Plus /></el-icon>
              </el-upload>
              <div class="upload-tip">
                <p>請上傳餐廳營業執照、食品業登記證等相關證件</p>
              </div>
            </div>
          </el-form-item>
          
          <el-form-item label="餐廳照片" prop="restaurantPhotos">
            <div class="upload-section">
              <el-upload
                ref="photoUploadRef"
                :file-list="form.restaurantPhotos"
                :on-change="(file, files) => handleFileChange('restaurantPhotos', file, files)"
                :on-remove="(file, files) => handleFileRemove('restaurantPhotos', file, files)"
                :before-upload="beforeUpload"
                :auto-upload="false"
                accept="image/*"
                list-type="picture-card"
                :limit="10"
              >
                <el-icon><Plus /></el-icon>
              </el-upload>
              <div class="upload-tip">
                <p>請上傳餐廳外觀、內部環境、料理等照片（選填，最多10張）</p>
              </div>
            </div>
          </el-form-item>
        </div>

        <!-- 步驟4: 確認提交 -->
        <div v-show="currentStep === 3" class="form-step">
          <div class="step-header">
            <h3>確認申請資訊</h3>
            <p>請仔細檢查以下資訊，確認無誤後提交申請</p>
          </div>
          
          <div class="confirmation-content">
            <!-- 申請人資訊 -->
            <div class="info-section">
              <h4>申請人資訊</h4>
              <div class="info-grid">
                <div class="info-item">
                  <label>姓名：</label>
                  <span>{{ form.applicantName }}</span>
                </div>
                <div class="info-item">
                  <label>身份證號：</label>
                  <span>{{ maskIdNumber(form.idNumber) }}</span>
                </div>
                <div class="info-item">
                  <label>聯絡電話：</label>
                  <span>{{ form.phone }}</span>
                </div>
                <div class="info-item">
                  <label>電子郵件：</label>
                  <span>{{ form.email }}</span>
                </div>
              </div>
            </div>
            
            <!-- 餐廳資訊 -->
            <div class="info-section">
              <h4>餐廳資訊</h4>
              <div class="info-grid">
                <div class="info-item">
                  <label>餐廳名稱：</label>
                  <span>{{ form.restaurantName }}</span>
                </div>
                <div class="info-item">
                  <label>餐廳類型：</label>
                  <span>{{ getRestaurantTypeLabel(form.restaurantType) }}</span>
                </div>
                <div class="info-item">
                  <label>料理類型：</label>
                  <span>{{ getCuisineTypesLabel(form.cuisineTypes) }}</span>
                </div>
                <div class="info-item">
                  <label>餐廳地址：</label>
                  <span>{{ form.restaurantAddress }}</span>
                </div>
                <div class="info-item">
                  <label>座位數量：</label>
                  <span>{{ form.seatCount }}位</span>
                </div>
              </div>
            </div>
            
            <!-- 上傳文件統計 -->
            <div class="info-section">
              <h4>上傳文件</h4>
              <div class="document-summary">
                <div class="doc-item">
                  <i class="fas fa-id-card"></i>
                  <span>身份證明：{{ form.idDocuments.length }} 個檔案</span>
                </div>
                <div class="doc-item">
                  <i class="fas fa-certificate"></i>
                  <span>營業執照：{{ form.businessLicenses.length }} 個檔案</span>
                </div>
                <div class="doc-item">
                  <i class="fas fa-images"></i>
                  <span>餐廳照片：{{ form.restaurantPhotos.length }} 張照片</span>
                </div>
              </div>
            </div>
            
            <!-- 同意條款 -->
            <div class="agreement-section">
              <el-checkbox v-model="form.agreeTerms" size="large">
                我已閱讀並同意
                <el-link type="primary" @click="showTermsDialog = true">服務條款</el-link>
                和
                <el-link type="primary" @click="showPrivacyDialog = true">隱私政策</el-link>
              </el-checkbox>
            </div>
          </div>
        </div>
      </el-form>
    </div>

    <!-- 操作按鈕 -->
    <div class="form-actions">
      <el-button 
        v-if="currentStep > 0" 
        @click="previousStep"
        :disabled="submitting"
      >
        上一步
      </el-button>
      
      <el-button 
        v-if="currentStep < 3" 
        type="primary" 
        @click="nextStep"
        :disabled="submitting"
      >
        下一步
      </el-button>
      
      <el-button 
        v-if="currentStep === 3" 
        type="primary" 
        :loading="submitting"
        :disabled="!form.agreeTerms"
        @click="submitApplication"
      >
        {{ submitting ? '提交中...' : '提交申請' }}
      </el-button>
    </div>

    <!-- 服務條款對話框 -->
    <el-dialog v-model="showTermsDialog" title="服務條款" width="600px">
      <div class="terms-content">
        <h4>餐廳管理者申請服務條款</h4>
        <p>1. 申請人必須提供真實、準確的個人和餐廳資訊。</p>
        <p>2. 申請人必須是餐廳的合法經營者或授權代表。</p>
        <p>3. 提交的所有文件必須真實有效，如發現虛假資訊將取消申請資格。</p>
        <p>4. 審核過程可能需要3-7個工作日，請耐心等待。</p>
        <p>5. 平台保留最終審核權，可能要求補充額外資料。</p>
        <!-- 更多條款內容 -->
      </div>
      <template #footer>
        <el-button @click="showTermsDialog = false">關閉</el-button>
      </template>
    </el-dialog>

    <!-- 隱私政策對話框 -->
    <el-dialog v-model="showPrivacyDialog" title="隱私政策" width="600px">
      <div class="privacy-content">
        <h4>隱私政策</h4>
        <p>1. 我們將妥善保護您提供的個人資訊。</p>
        <p>2. 您的資訊僅用於申請審核和後續服務提供。</p>
        <p>3. 未經您同意，我們不會向第三方透露您的個人資訊。</p>
        <p>4. 您有權查詢、修改或刪除您的個人資訊。</p>
        <!-- 更多隱私政策內容 -->
      </div>
      <template #footer>
        <el-button @click="showPrivacyDialog = false">關閉</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { 
  ElForm, ElFormItem, ElInput, ElInputNumber, ElSelect, ElOption, 
  ElTimePicker, ElUpload, ElButton, ElSteps, ElStep, ElCheckbox, 
  ElDialog, ElLink, ElMessage, ElIcon 
} from 'element-plus';
import { Plus } from '@element-plus/icons-vue';

const router = useRouter();
const authStore = useAuthStore();

// 響應式資料
const formRef = ref();
const currentStep = ref(0);
const submitting = ref(false);
const showTermsDialog = ref(false);
const showPrivacyDialog = ref(false);

const form = reactive({
  // 申請人資訊
  applicantName: '',
  idNumber: '',
  phone: '',
  email: '',
  address: '',
  
  // 餐廳資訊
  restaurantName: '',
  restaurantType: '',
  cuisineTypes: [],
  restaurantAddress: '',
  restaurantPhone: '',
  weekdayHours: [],
  weekendHours: [],
  seatCount: null,
  description: '',
  
  // 文件
  idDocuments: [],
  businessLicenses: [],
  restaurantPhotos: [],
  
  // 同意條款
  agreeTerms: false
});

// 選項資料
const restaurantTypes = ref([
  { label: '精緻餐廳', value: 'fine_dining' },
  { label: '休閒餐廳', value: 'casual_dining' },
  { label: '快餐店', value: 'fast_food' },
  { label: '咖啡廳', value: 'cafe' },
  { label: '酒吧', value: 'bar' },
  { label: '小吃店', value: 'snack_bar' },
  { label: '其他', value: 'other' }
]);

const cuisineTypes = ref([
  { label: '中式料理', value: 'chinese' },
  { label: '日式料理', value: 'japanese' },
  { label: '韓式料理', value: 'korean' },
  { label: '西式料理', value: 'western' },
  { label: '義式料理', value: 'italian' },
  { label: '泰式料理', value: 'thai' },
  { label: '印度料理', value: 'indian' },
  { label: '素食', value: 'vegetarian' },
  { label: '其他', value: 'other' }
]);

// 表單驗證規則
const rules = {
  applicantName: [
    { required: true, message: '請輸入申請人姓名', trigger: 'blur' },
    { min: 2, max: 20, message: '姓名長度應為2-20個字符', trigger: 'blur' }
  ],
  idNumber: [
    { required: true, message: '請輸入身份證號', trigger: 'blur' },
    { pattern: /^[A-Z][0-9]{9}$/, message: '請輸入正確的身份證號格式', trigger: 'blur' }
  ],
  phone: [
    { required: true, message: '請輸入聯絡電話', trigger: 'blur' },
    { pattern: /^09\d{8}$/, message: '請輸入正確的手機號碼格式', trigger: 'blur' }
  ],
  email: [
    { required: true, message: '請輸入電子郵件', trigger: 'blur' },
    { type: 'email', message: '請輸入正確的郵件格式', trigger: 'blur' }
  ],
  address: [
    { required: true, message: '請輸入聯絡地址', trigger: 'blur' },
    { min: 10, max: 200, message: '地址長度應為10-200個字符', trigger: 'blur' }
  ],
  restaurantName: [
    { required: true, message: '請輸入餐廳名稱', trigger: 'blur' },
    { min: 2, max: 50, message: '餐廳名稱長度應為2-50個字符', trigger: 'blur' }
  ],
  restaurantType: [
    { required: true, message: '請選擇餐廳類型', trigger: 'change' }
  ],
  cuisineTypes: [
    { required: true, message: '請選擇至少一種料理類型', trigger: 'change' }
  ],
  restaurantAddress: [
    { required: true, message: '請輸入餐廳地址', trigger: 'blur' },
    { min: 10, max: 200, message: '地址長度應為10-200個字符', trigger: 'blur' }
  ],
  restaurantPhone: [
    { required: true, message: '請輸入餐廳電話', trigger: 'blur' }
  ],
  seatCount: [
    { required: true, message: '請輸入座位數量', trigger: 'blur' },
    { type: 'number', min: 1, max: 500, message: '座位數量應為1-500', trigger: 'blur' }
  ]
};

// 方法
const nextStep = async () => {
  if (!formRef.value) return;
  
  try {
    // 驗證當前步驟的表單
    await validateCurrentStep();
    
    if (currentStep.value < 3) {
      currentStep.value++;
    }
  } catch (error) {
    console.error('表單驗證失敗:', error);
  }
};

const previousStep = () => {
  if (currentStep.value > 0) {
    currentStep.value--;
  }
};

const validateCurrentStep = async () => {
  const stepFields = {
    0: ['applicantName', 'idNumber', 'phone', 'email', 'address'],
    1: ['restaurantName', 'restaurantType', 'cuisineTypes', 'restaurantAddress', 'restaurantPhone', 'seatCount'],
    2: [], // 文件上傳步驟的驗證在 handleFileChange 中處理
    3: [] // 確認步驟不需要額外驗證
  };
  
  const fieldsToValidate = stepFields[currentStep.value];
  
  if (fieldsToValidate.length > 0) {
    await formRef.value.validateField(fieldsToValidate);
  }
  
  // 步驟2額外驗證營業時間
  if (currentStep.value === 1) {
    if (!form.weekdayHours || form.weekdayHours.length !== 2) {
      throw new Error('請設定平日營業時間');
    }
    if (!form.weekendHours || form.weekendHours.length !== 2) {
      throw new Error('請設定假日營業時間');
    }
  }
  
  // 步驟3驗證必要文件
  if (currentStep.value === 2) {
    if (form.idDocuments.length === 0) {
      throw new Error('請上傳身份證明文件');
    }
    if (form.businessLicenses.length === 0) {
      throw new Error('請上傳營業執照');
    }
  }
};

const handleFileChange = (field, file, files) => {
  form[field] = files;
};

const handleFileRemove = (field, file, files) => {
  form[field] = files;
};

const beforeUpload = (file) => {
  const isValidType = file.type.startsWith('image/') || file.type === 'application/pdf';
  if (!isValidType) {
    ElMessage.error('只能上傳圖片或PDF檔案！');
    return false;
  }
  
  const isLt10M = file.size / 1024 / 1024 < 10;
  if (!isLt10M) {
    ElMessage.error('檔案大小不能超過 10MB！');
    return false;
  }
  
  return false; // 阻止自動上傳
};

const submitApplication = async () => {
  try {
    submitting.value = true;
    
    // 最終驗證
    await formRef.value.validate();
    
    if (!form.agreeTerms) {
      ElMessage.error('請先同意服務條款和隱私政策');
      return;
    }
    
    // 準備提交資料
    const applicationData = prepareApplicationData();
    
    // 提交申請
    await submitToServer(applicationData);
    
    ElMessage.success('申請提交成功！我們將在3-7個工作日內完成審核');
    
    // 跳轉到申請狀態頁面
    router.push('/member/application/status');
    
  } catch (error) {
    console.error('提交申請失敗:', error);
    ElMessage.error('提交申請失敗，請重試');
  } finally {
    submitting.value = false;
  }
};

const prepareApplicationData = () => {
  const formData = new FormData();
  
  // 基本資訊
  Object.keys(form).forEach(key => {
    if (key.endsWith('Documents') || key.endsWith('Licenses') || key.endsWith('Photos')) {
      // 處理檔案
      form[key].forEach((file, index) => {
        if (file.raw) {
          formData.append(`${key}[${index}]`, file.raw);
        }
      });
    } else if (Array.isArray(form[key])) {
      // 處理陣列
      formData.append(key, JSON.stringify(form[key]));
    } else {
      // 處理一般欄位
      formData.append(key, form[key]);
    }
  });
  
  return formData;
};

const submitToServer = async (applicationData) => {
  // 這裡應該調用實際的 API
  // const response = await applicationApi.submitApplication(applicationData);
  // return response.data;
  
  // 模擬提交
  return new Promise((resolve) => {
    setTimeout(resolve, 2000);
  });
};

// 輔助方法
const maskIdNumber = (idNumber) => {
  if (!idNumber || idNumber.length < 4) return idNumber;
  return idNumber.substring(0, 2) + '****' + idNumber.substring(6);
};

const getRestaurantTypeLabel = (value) => {
  const type = restaurantTypes.value.find(t => t.value === value);
  return type ? type.label : value;
};

const getCuisineTypesLabel = (values) => {
  return values.map(value => {
    const type = cuisineTypes.value.find(t => t.value === value);
    return type ? type.label : value;
  }).join('、');
};
</script>

<style scoped>
.application-form {
  max-width: 800px;
  margin: 0 auto;
  padding: 24px;
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}

.page-header {
  margin-bottom: 32px;
}

.header-content {
  text-align: center;
  margin-bottom: 24px;
}

.page-title {
  font-size: 28px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.page-description {
  font-size: 16px;
  color: #666;
  margin: 0;
}

.progress-indicator {
  padding: 0 20px;
}

.form-container {
  margin-bottom: 32px;
}

.form-step {
  min-height: 400px;
}

.step-header {
  margin-bottom: 24px;
  padding-bottom: 16px;
  border-bottom: 1px solid #ebeef5;
}

.step-header h3 {
  font-size: 20px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.step-header p {
  font-size: 14px;
  color: #666;
  margin: 0;
}

.business-hours {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.hours-row {
  display: flex;
  align-items: center;
  gap: 16px;
}

.day-label {
  width: 60px;
  font-weight: 500;
  color: #333;
}

.upload-section {
  width: 100%;
}

.upload-tip {
  margin-top: 8px;
  font-size: 12px;
  color: #666;
}

.upload-tip p {
  margin: 4px 0;
}

.confirmation-content {
  background: #f8f9fa;
  padding: 24px;
  border-radius: 8px;
}

.info-section {
  margin-bottom: 24px;
}

.info-section h4 {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin-bottom: 12px;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 12px;
}

.info-item {
  display: flex;
  align-items: center;
}

.info-item label {
  font-weight: 500;
  color: #666;
  min-width: 80px;
}

.info-item span {
  color: #333;
}

.document-summary {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.doc-item {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #333;
}

.doc-item i {
  color: #409EFF;
  width: 16px;
}

.agreement-section {
  margin-top: 24px;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
  text-align: center;
}

.form-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
  padding-top: 24px;
  border-top: 1px solid #ebeef5;
}

.terms-content,
.privacy-content {
  max-height: 400px;
  overflow-y: auto;
  padding: 16px;
  background: #f8f9fa;
  border-radius: 8px;
}

.terms-content h4,
.privacy-content h4 {
  margin-bottom: 16px;
  color: #333;
}

.terms-content p,
.privacy-content p {
  margin-bottom: 12px;
  line-height: 1.6;
  color: #666;
}

:deep(.el-upload--picture-card) {
  width: 100px;
  height: 100px;
}

:deep(.el-upload-list--picture-card .el-upload-list__item) {
  width: 100px;
  height: 100px;
}

@media (max-width: 768px) {
  .application-form {
    padding: 16px;
  }
  
  .page-title {
    font-size: 24px;
  }
  
  .progress-indicator {
    padding: 0;
  }
  
  .hours-row {
    flex-direction: column;
    align-items: flex-start;
    gap: 8px;
  }
  
  .day-label {
    width: auto;
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
  
  .form-actions {
    flex-direction: column;
  }
  
  .form-actions .el-button {
    width: 100%;
  }
}
</style>
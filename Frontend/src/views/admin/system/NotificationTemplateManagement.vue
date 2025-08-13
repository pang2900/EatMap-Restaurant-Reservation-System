<template>
    <div class="notification-template-management">
        <div class="page-header">
            <h2>通知模板管理</h2>
            <div class="header-actions">
                <el-button type="primary" @click="showCreateTemplateDialog">
                    <i class="fas fa-plus"></i>
                    新增模板
                </el-button>
                <el-button @click="refreshData">
                    <i class="fas fa-sync-alt"></i>
                    重新整理
                </el-button>
            </div>
        </div>

        <!-- 篩選器 -->
        <div class="filter-bar">
            <el-select v-model="typeFilter" placeholder="篩選通知類型" style="width: 200px">
                <el-option label="全部類型" value=""></el-option>
                <el-option v-for="type in notificationTypes" :key="type.value" :label="type.label"
                    :value="type.value"></el-option>
            </el-select>
            <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px; margin-left: 10px">
                <el-option label="全部狀態" value=""></el-option>
                <el-option label="啟用" :value="true"></el-option>
                <el-option label="停用" :value="false"></el-option>
            </el-select>
        </div>

        <!-- 模板列表 -->
        <el-table :data="filteredTemplates" v-loading="loading" style="width: 100%">
            <el-table-column prop="templateId" label="ID" width="80"></el-table-column>
            <el-table-column prop="templateName" label="模板名稱" width="200"></el-table-column>
            <el-table-column prop="notificationType" label="通知類型" width="120">
                <template #default="{ row }">
                    <el-tag :type="getTypeTagType(row.notificationType)">
                        {{ getTypeLabel(row.notificationType) }}
                    </el-tag>
                </template>
            </el-table-column>
            <el-table-column prop="title" label="標題" show-overflow-tooltip></el-table-column>
            <el-table-column label="通道" width="120">
                <template #default="{ row }">
                    <div class="channel-tags">
                        <el-tag v-if="row.isPush" size="small" type="primary">Push</el-tag>
                        <el-tag v-if="row.isEmail" size="small" type="success">Email</el-tag>
                        <el-tag v-if="row.isSms" size="small" type="warning">SMS</el-tag>
                    </div>
                </template>
            </el-table-column>
            <el-table-column prop="priority" label="優先級" width="80">
                <template #default="{ row }">
                    <el-tag :type="getPriorityTagType(row.priority)">{{ row.priority }}</el-tag>
                </template>
            </el-table-column>
            <el-table-column prop="isActive" label="狀態" width="80">
                <template #default="{ row }">
                    <el-tag :type="row.isActive ? 'success' : 'danger'">
                        {{ row.isActive ? '啟用' : '停用' }}
                    </el-tag>
                </template>
            </el-table-column>
            <el-table-column label="操作" width="320">
                <template #default="{ row }">
                    <div class="action-buttons">
                        <div class="button-row">
                            <el-button size="small" @click="previewTemplate(row)" title="預覽模板">
                                <i class="fas fa-eye"></i>
                            </el-button>
                            <el-button size="small" type="primary" @click="editTemplate(row)" title="編輯模板">
                                <i class="fas fa-edit"></i>
                            </el-button>
                            <el-button size="small" :type="row.isActive ? 'danger' : 'success'"
                                @click="toggleTemplateStatus(row)" :title="row.isActive ? '停用模板' : '啟用模板'">
                                <i :class="row.isActive ? 'fas fa-pause' : 'fas fa-play'"></i>
                            </el-button>
                            <el-button size="small" type="warning" @click="testTemplate(row)" title="測試模板">
                                <i class="fas fa-flask"></i>
                            </el-button>
                            <el-popconfirm title="確定要刪除這個模板嗎？" @confirm="deleteTemplate(row)">
                                <template #reference>
                                    <el-button size="small" type="danger" title="刪除模板">
                                        <i class="fas fa-trash"></i>
                                    </el-button>
                                </template>
                            </el-popconfirm>
                        </div>
                    </div>
                </template>
            </el-table-column>
        </el-table>

        <!-- 創建/編輯模板對話框 -->
        <el-dialog v-model="templateDialogVisible" :title="isEditMode ? '編輯模板' : '新增模板'" width="800px"
            :close-on-click-modal="false">
            <el-form :model="templateForm" :rules="templateRules" ref="templateFormRef" label-width="120px">
                <el-row :gutter="20">
                    <el-col :span="12">
                        <el-form-item label="模板名稱" prop="templateName">
                            <el-input v-model="templateForm.templateName" placeholder="請輸入模板名稱"></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item label="通知類型" prop="notificationType">
                            <el-select v-model="templateForm.notificationType" placeholder="選擇通知類型" style="width: 100%">
                                <el-option v-for="type in notificationTypes" :key="type.value" :label="type.label"
                                    :value="type.value"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                </el-row>

                <el-form-item label="標題" prop="title">
                    <el-input v-model="templateForm.title" placeholder="請輸入通知標題，可使用變數 {變數名}"></el-input>
                </el-form-item>

                <el-form-item label="內容" prop="content">
                    <el-input v-model="templateForm.content" type="textarea" :rows="5"
                        placeholder="請輸入通知內容，可使用變數 {變數名}"></el-input>
                </el-form-item>

                <el-row :gutter="20">
                    <el-col :span="12">
                        <el-form-item label="發送通道">
                            <el-checkbox-group v-model="templateForm.channels">
                                <el-checkbox label="push">Push 通知</el-checkbox>
                                <el-checkbox label="email">Email</el-checkbox>
                                <el-checkbox label="sms">SMS</el-checkbox>
                            </el-checkbox-group>
                        </el-form-item>
                    </el-col>
                    <el-col :span="12">
                        <el-form-item label="優先級" prop="priority">
                            <el-select v-model="templateForm.priority" placeholder="選擇優先級">
                                <el-option label="1 - 最高" :value="1"></el-option>
                                <el-option label="2 - 高" :value="2"></el-option>
                                <el-option label="3 - 中等" :value="3"></el-option>
                                <el-option label="4 - 低" :value="4"></el-option>
                                <el-option label="5 - 最低" :value="5"></el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                </el-row>

                <el-form-item label="變數列表">
                    <div class="variables-section">
                        <el-tag v-for="(variable, index) in templateForm.variables" :key="index" closable
                            @close="removeVariable(index)" style="margin: 5px">
                            {{ variable }}
                        </el-tag>
                        <el-input v-if="showVariableInput" ref="variableInputRef" v-model="newVariable" size="small"
                            style="width: 120px; margin: 5px" @keyup.enter="addVariable" @blur="addVariable"></el-input>
                        <el-button v-else size="small" @click="showAddVariable">+ 新增變數</el-button>
                    </div>
                </el-form-item>

                <el-form-item label="描述">
                    <el-input v-model="templateForm.description" type="textarea" :rows="2"
                        placeholder="請輸入模板描述"></el-input>
                </el-form-item>

                <el-form-item label="狀態">
                    <el-switch v-model="templateForm.isActive" active-text="啟用" inactive-text="停用"></el-switch>
                </el-form-item>
            </el-form>
            <template #footer>
                <el-button @click="templateDialogVisible = false">取消</el-button>
                <el-button type="primary" @click="saveTemplate" :loading="saving">
                    {{ isEditMode ? '更新' : '創建' }}
                </el-button>
            </template>
        </el-dialog>

        <!-- 預覽模板對話框 -->
        <el-dialog v-model="previewDialogVisible" title="模板預覽" width="600px">
            <div class="preview-content">
                <div class="template-info">
                    <h4>{{ currentTemplate?.templateName }}</h4>
                    <p>類型: {{ getTypeLabel(currentTemplate?.notificationType) }}</p>
                </div>

                <div class="variable-inputs" v-if="currentTemplate?.variables?.length">
                    <h5>變數值設定</h5>
                    <el-form label-width="100px">
                        <el-form-item v-for="variable in currentTemplate.variables" :key="variable" :label="variable">
                            <el-input v-model="previewVariables[variable]" :placeholder="`輸入 ${variable} 的值`"
                                @input="updatePreview"></el-input>
                        </el-form-item>
                    </el-form>
                </div>

                <div class="preview-result">
                    <h5>預覽結果</h5>
                    <div class="preview-card">
                        <div class="preview-title">{{ previewResult.title }}</div>
                        <div class="preview-content-text">{{ previewResult.content }}</div>
                    </div>
                </div>
            </div>
            <template #footer>
                <el-button @click="previewDialogVisible = false">關閉</el-button>
            </template>
        </el-dialog>

        <!-- 測試模板對話框 -->
        <el-dialog v-model="testDialogVisible" title="測試模板" width="500px">
            <el-form label-width="100px">
                <el-form-item label="測試用戶">
                    <el-select v-model="testForm.userId" placeholder="選擇測試用戶" style="width: 100%">
                        <el-option label="當前管理員" :value="1"></el-option>
                        <el-option label="測試用戶1" :value="2"></el-option>
                        <el-option label="測試用戶2" :value="3"></el-option>
                    </el-select>
                </el-form-item>

                <el-form-item v-for="variable in currentTemplate?.variables" :key="variable" :label="variable">
                    <el-input v-model="testVariables[variable]" :placeholder="`輸入 ${variable} 的值`"></el-input>
                </el-form-item>
            </el-form>
            <template #footer>
                <el-button @click="testDialogVisible = false">取消</el-button>
                <el-button type="primary" @click="sendTestNotification" :loading="testing">
                    發送測試
                </el-button>
            </template>
        </el-dialog>
    </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, nextTick } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import api from '@/api/api';

// 響應式資料
const loading = ref(false);
const saving = ref(false);
const testing = ref(false);
const typeFilter = ref('');
const statusFilter = ref('');

const templates = ref([]);
const notificationTypes = ref([]);
const currentTemplate = ref(null);

// 對話框狀態
const templateDialogVisible = ref(false);
const previewDialogVisible = ref(false);
const testDialogVisible = ref(false);
const isEditMode = ref(false);

// 變數輸入
const showVariableInput = ref(false);
const newVariable = ref('');
const variableInputRef = ref();

// 表單資料
const templateForm = reactive({
    templateName: '',
    notificationType: '',
    title: '',
    content: '',
    channels: ['push'],
    priority: 3,
    variables: [],
    description: '',
    isActive: true
});

const templateRules = {
    templateName: [
        { required: true, message: '請輸入模板名稱', trigger: 'blur' }
    ],
    notificationType: [
        { required: true, message: '請選擇通知類型', trigger: 'change' }
    ],
    title: [
        { required: true, message: '請輸入標題', trigger: 'blur' }
    ],
    content: [
        { required: true, message: '請輸入內容', trigger: 'blur' }
    ],
    priority: [
        { required: true, message: '請選擇優先級', trigger: 'change' }
    ]
};

const previewVariables = reactive({});
const previewResult = reactive({
    title: '',
    content: ''
});

const testForm = reactive({
    userId: 1
});

const testVariables = reactive({});

// 計算屬性
const filteredTemplates = computed(() => {
    let filtered = templates.value;

    if (typeFilter.value) {
        filtered = filtered.filter(t => t.notificationType === typeFilter.value);
    }

    if (statusFilter.value !== '') {
        filtered = filtered.filter(t => t.isActive === statusFilter.value);
    }

    return filtered;
});

// 方法
const refreshData = async () => {
    await fetchTemplates();
};

const fetchTemplates = async () => {
    loading.value = true;
    try {
        const response = await api.get('/admin/notification-templates');

        if (response.data.success) {
            templates.value = response.data.data || [];
        }
    } catch (error) {
        console.error('獲取模板列表失敗:', error);
        ElMessage.error('獲取模板列表失敗');
    } finally {
        loading.value = false;
    }
};

const fetchNotificationTypes = async () => {
    try {
        const response = await api.get('/admin/notification-templates/notification-types');

        if (response.data.success) {
            notificationTypes.value = response.data.data || [];
        }
    } catch (error) {
        console.error('獲取通知類型失敗:', error);
    }
};

const showCreateTemplateDialog = () => {
    isEditMode.value = false;
    resetTemplateForm();
    templateDialogVisible.value = true;
};

const editTemplate = (template) => {
    isEditMode.value = true;
    Object.assign(templateForm, {
        templateId: template.templateId,
        templateName: template.templateName,
        notificationType: template.notificationType,
        title: template.title,
        content: template.content,
        channels: getChannelsArray(template),
        priority: template.priority,
        variables: [...(template.variables || [])],
        description: template.description || '',
        isActive: template.isActive
    });
    templateDialogVisible.value = true;
};

const saveTemplate = async () => {
    saving.value = true;
    try {
        const data = {
            templateName: templateForm.templateName,
            notificationType: templateForm.notificationType,
            title: templateForm.title,
            content: templateForm.content,
            isPush: templateForm.channels.includes('push'),
            isEmail: templateForm.channels.includes('email'),
            isSms: templateForm.channels.includes('sms'),
            priority: templateForm.priority,
            variables: templateForm.variables,
            description: templateForm.description,
            isActive: templateForm.isActive
        };

        let response;
        if (isEditMode.value) {
            response = await api.put(`/admin/notification-templates/${templateForm.templateId}`, data);
        } else {
            response = await api.post('/admin/notification-templates', data);
        }

        if (response.data.success) {
            ElMessage.success(isEditMode.value ? '模板更新成功' : '模板創建成功');
            templateDialogVisible.value = false;
            await fetchTemplates();
        }
    } catch (error) {
        console.error('保存模板失敗:', error);
        ElMessage.error('保存模板失敗');
    } finally {
        saving.value = false;
    }
};

const toggleTemplateStatus = async (template) => {
    try {
        const response = await api.put(`/admin/notification-templates/${template.templateId}/toggle-status`);

        if (response.data.success) {
            ElMessage.success(response.data.message);
            await fetchTemplates();
        }
    } catch (error) {
        console.error('切換模板狀態失敗:', error);
        ElMessage.error('切換模板狀態失敗');
    }
};

const deleteTemplate = async (template) => {
    try {
        const response = await api.delete(`/admin/notification-templates/${template.templateId}`);

        if (response.data.success) {
            ElMessage.success('模板刪除成功');
            await fetchTemplates();
        }
    } catch (error) {
        console.error('刪除模板失敗:', error);
        ElMessage.error('刪除模板失敗');
    }
};

const previewTemplate = async (template) => {
    currentTemplate.value = template;

    // 初始化預覽變數
    if (template.variables) {
        template.variables.forEach(variable => {
            previewVariables[variable] = `{${variable}}`;
        });
    }

    updatePreview();
    previewDialogVisible.value = true;
};

const updatePreview = async () => {
    if (!currentTemplate.value) return;

    try {
        const response = await api.post(
            `/admin/notification-templates/${currentTemplate.value.templateId}/preview`,
            previewVariables
        );

        if (response.data.success) {
            Object.assign(previewResult, response.data.data);
        }
    } catch (error) {
        console.error('預覽模板失敗:', error);
    }
};

const testTemplate = (template) => {
    currentTemplate.value = template;

    // 初始化測試變數
    if (template.variables) {
        template.variables.forEach(variable => {
            testVariables[variable] = `測試${variable}`;
        });
    }

    testDialogVisible.value = true;
};

const sendTestNotification = async () => {
    testing.value = true;
    try {
        // 這裡應該調用測試發送 API
        await new Promise(resolve => setTimeout(resolve, 1000)); // 模擬 API 調用

        ElMessage.success('測試通知發送成功');
        testDialogVisible.value = false;
    } catch (error) {
        console.error('發送測試通知失敗:', error);
        ElMessage.error('發送測試通知失敗');
    } finally {
        testing.value = false;
    }
};

// 變數管理
const showAddVariable = () => {
    showVariableInput.value = true;
    nextTick(() => {
        variableInputRef.value?.focus();
    });
};

const addVariable = () => {
    if (newVariable.value && !templateForm.variables.includes(newVariable.value)) {
        templateForm.variables.push(newVariable.value);
    }
    newVariable.value = '';
    showVariableInput.value = false;
};

const removeVariable = (index) => {
    templateForm.variables.splice(index, 1);
};

// 輔助方法
const resetTemplateForm = () => {
    Object.assign(templateForm, {
        templateName: '',
        notificationType: '',
        title: '',
        content: '',
        channels: ['push'],
        priority: 3,
        variables: [],
        description: '',
        isActive: true
    });
};

const getChannelsArray = (template) => {
    const channels = [];
    if (template.isPush) channels.push('push');
    if (template.isEmail) channels.push('email');
    if (template.isSms) channels.push('sms');
    return channels;
};

const getTypeLabel = (type) => {
    const typeObj = notificationTypes.value.find(t => t.value === type);
    return typeObj?.label || type;
};

const getTypeTagType = (type) => {
    const typeMap = {
        'System': 'danger',
        'Reservation': 'primary',
        'Order': 'success',
        'Comment': 'warning',
        'Member': 'info',
        'Restaurant': 'primary',
        'Payment': 'success',
        'Promotion': 'warning'
    };
    return typeMap[type] || 'info';
};

const getPriorityTagType = (priority) => {
    if (priority <= 2) return 'danger';
    if (priority === 3) return 'warning';
    return 'success';
};

// 生命週期
onMounted(() => {
    fetchTemplates();
    fetchNotificationTypes();
});
</script>

<style scoped>
.notification-template-management {
    padding: 20px;
}

.page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.page-header h2 {
    margin: 0;
    color: #2c3e50;
}

.header-actions {
    display: flex;
    gap: 10px;
}

.filter-bar {
    margin-bottom: 20px;
    display: flex;
    align-items: center;
}

.channel-tags {
    display: flex;
    flex-wrap: wrap;
    gap: 5px;
}

.variables-section {
    border: 1px dashed #d9d9d9;
    border-radius: 4px;
    padding: 10px;
    min-height: 40px;
}

.preview-content {
    max-height: 500px;
    overflow-y: auto;
}

.template-info {
    margin-bottom: 20px;
    padding: 15px;
    background: #f8f9fa;
    border-radius: 5px;
}

.template-info h4 {
    margin: 0 0 5px 0;
    color: #2c3e50;
}

.template-info p {
    margin: 0;
    color: #6c757d;
}

.variable-inputs {
    margin-bottom: 20px;
}

.variable-inputs h5 {
    margin-bottom: 15px;
    color: #495057;
}

.preview-result h5 {
    margin-bottom: 15px;
    color: #495057;
}

.preview-card {
    border: 1px solid #e9ecef;
    border-radius: 8px;
    padding: 15px;
    background: white;
}

.preview-title {
    font-weight: bold;
    font-size: 16px;
    color: #2c3e50;
    margin-bottom: 10px;
}

.preview-content-text {
    color: #495057;
    line-height: 1.5;
}

/* 操作按鈕樣式 */
.action-buttons {
    display: flex;
    justify-content: center;
    width: 100%;
}

.button-row {
    display: flex;
    gap: 4px;
    align-items: center;
    flex-wrap: wrap;
    justify-content: center;
}

.action-buttons .el-button {
    min-width: 32px;
    height: 32px;
    padding: 8px;
    display: flex;
    align-items: center;
    justify-content: center;
}

.action-buttons .el-button i {
    font-size: 14px;
    margin: 0;
}

.action-buttons .el-button:hover {
    transform: translateY(-1px);
    transition: all 0.2s ease;
}

@media (max-width: 768px) {
    .notification-template-management {
        padding: 10px;
    }

    .page-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 10px;
    }

    .filter-bar {
        flex-direction: column;
        align-items: flex-start;
        gap: 10px;
    }

    .filter-bar .el-select {
        width: 100% !important;
    }

    .action-buttons {
        width: 100%;
    }

    .button-row {
        width: 100%;
        justify-content: space-around;
    }

    .action-buttons .el-button {
        min-width: 28px;
        height: 28px;
        padding: 6px;
        font-size: 12px;
    }

    .action-buttons .el-button i {
        font-size: 12px;
    }
}
</style>
<template>
  <div class="user-permission-editor">
    <h3>用戶權限編輯</h3>
    <div class="permission-list">
      <div v-for="permission in permissions" :key="permission.id" class="permission-item">
        <label>
          <input 
            type="checkbox" 
            :checked="userPermissions.includes(permission.id)"
            @change="togglePermission(permission.id)"
          />
          {{ permission.name }}
        </label>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

// 用戶權限編輯器組件
const props = defineProps({
  userPermissions: Array,
  permissions: Array
})

const emit = defineEmits(['update:userPermissions'])

const togglePermission = (permissionId) => {
  const newPermissions = [...props.userPermissions]
  const index = newPermissions.indexOf(permissionId)
  
  if (index > -1) {
    newPermissions.splice(index, 1)
  } else {
    newPermissions.push(permissionId)
  }
  
  emit('update:userPermissions', newPermissions)
}
</script>

<style scoped>
.user-permission-editor {
  padding: 1rem;
  border: 1px solid #e5e7eb;
  border-radius: 0.5rem;
}

.permission-list {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 0.5rem;
  margin-top: 1rem;
}

.permission-item label {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  cursor: pointer;
}
</style>
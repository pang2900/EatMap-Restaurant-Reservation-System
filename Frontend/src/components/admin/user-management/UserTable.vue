<template>
  <div class="user-table">
    <DataTable>
      <template #header>
        <tr>
          <th>用戶ID</th>
          <th>姓名</th>
          <th>電子郵件</th>
          <th>角色</th>
          <th>操作</th>
        </tr>
      </template>
      <template #body>
        <slot></slot>
      </template>
    </DataTable>
  </div>
</template>

<script setup>
import DataTable from '@/components/common/tables/DataTable.vue'

// 用戶表格組件
</script>

<style scoped>
.user-table {
  /* 用戶表格樣式 */
}
</style>
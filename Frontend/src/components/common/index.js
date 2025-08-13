// Common Layout Components
export { default as NavBar } from './layout/NavBar.vue';
export { default as FooterComponent } from './layout/FooterComponent.vue';

// Common Form Components
export { default as BaseForm } from './forms/BaseForm.vue';
export { default as FormField } from './forms/FormField.vue';
export { default as FormValidation } from './forms/FormValidation.vue';
export { default as FormActions } from './forms/FormActions.vue';

// Common Table Components
export { default as DataTable } from './tables/DataTable.vue';
export { default as TablePagination } from './tables/TablePagination.vue';
export { default as TableFilters } from './tables/TableFilters.vue';
export { default as TableActions } from './tables/TableActions.vue';

// Common Chart Components
export { default as LineChart } from './charts/LineChart.vue';
export { default as BarChart } from './charts/BarChart.vue';
export { default as PieChart } from './charts/PieChart.vue';
export { default as ChartContainer } from './charts/ChartContainer.vue';

// Common Modal Components
export { default as BaseModal } from './modals/BaseModal.vue';
export { default as ConfirmModal } from './modals/ConfirmModal.vue';
export { default as InfoModal } from './modals/InfoModal.vue';

// Common Reservation Components
export { default as ReservationForm } from './reservation/ReservationForm.vue';

// Common Auth Components
export { default as GoogleLoginButton } from './auth/GoogleLoginButton.vue';

// Common Notification Components
export { default as NotificationButton } from './notifications/NotificationButton.vue';

// Dashboard Components
export { default as DashboardCard } from './dashboard/DashboardCard.vue';
export { default as StatCard } from './dashboard/StatCard.vue';
export { default as QuickActions } from './dashboard/QuickActions.vue';
export { default as EmptyState } from './dashboard/EmptyState.vue';
export { default as DashboardGrid } from './dashboard/DashboardGrid.vue';

// Dashboard Components (批量匯出)
export { DashboardComponents, installDashboardComponents } from './dashboard';

// Utility Components
export { default as PermissionTest } from './PermissionTest.vue';
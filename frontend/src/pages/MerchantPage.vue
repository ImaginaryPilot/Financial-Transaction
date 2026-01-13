<template>
  <div class="merchant-container">
    <MerchantFilterPanel @apply="applyFilters" @reset="resetFilters" :loading="loading" />

    <MerchantPaginationControls 
      :loading="loading"
      :current-page="currentPage"
      :page-size="pageSize"
      @refresh="loadMerchants"
      @previous="previousPage"
      @next="nextPage"
      @limitChange="onLimitChange"
    />

    <MerchantState :error="error" :merchants="merchants">
      <MerchantTable :merchants="merchants" />
    </MerchantState>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useMerchants } from '@/composables/useMerchants'
import MerchantFilterPanel from '@/components/merchants/MerchantFilterPanel.vue'
import MerchantPaginationControls from '@/components/merchants/MerchantPaginationControls.vue'
import MerchantState from '@/components/merchants/MerchantState.vue'
import MerchantTable from '@/components/merchants/MerchantTable.vue'

const initialQuery = {
  offset: 0,
  limit: 20,
}

const {
  merchants,
  loading,
  error,
  merchantQuery,
  currentPage,
  pageSize,
  loadMerchants,
  previousPage,
  nextPage,
  applyFilters,
  resetFilters,
} = useMerchants(initialQuery)

const onLimitChange = (newLimit: number) => {
  merchantQuery.value.limit = newLimit
  merchantQuery.value.offset = 0
  loadMerchants()
}

onMounted(async () => {
  loadMerchants()
})
</script>

<style scoped>
.merchant-container {
  padding: 20px 0;
}
</style>

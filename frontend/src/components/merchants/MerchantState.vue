<template>
  <div v-if="error" class="error-container">
    <div class="error-message">
      {{ error }}
    </div>
  </div>
  <div v-else-if="merchants.length === 0" class="empty-state">
    <p>No merchants found. Try adjusting your filters.</p>
  </div>
  <div v-else>
    <slot></slot>
  </div>
</template>

<script setup lang="ts">
import type { Merchant } from '../../services/apiClient'

defineProps<{
  error: string | null
  merchants: Merchant[]
}>()
</script>

<style scoped>
.error-container {
  margin-top: 20px;
}

.error-message {
  padding: 16px;
  background-color: #ffebee;
  color: #c62828;
  border: 1px solid #ef5350;
  border-radius: 4px;
  font-size: 14px;
}

.empty-state {
  text-align: center;
  padding: 40px 20px;
  color: #999;
  font-size: 16px;
}

.empty-state p {
  margin: 0;
}
</style>

<template>
  <div class="state-container">
    <div v-if="error" class="error-message">
      <strong>Error:</strong> {{ error }}
    </div>

    <div v-else-if="transactions.length > 0">
      <slot></slot>
    </div>

    <div v-else class="no-data-message">
      No transactions found. Try changing your filter settings.
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  error: string | null
  transactions: any[]
}>()
</script>

<style scoped>
.error-message {
  padding: 12px;
  background-color: #ffe6e6;
  color: #cc0000;
  border-radius: 4px;
  margin-bottom: 20px;
  border-left: 4px solid #cc0000;
}

.no-data-message {
  text-align: center;
  padding: 40px 20px;
  color: #999;
  font-size: 16px;
}
</style>

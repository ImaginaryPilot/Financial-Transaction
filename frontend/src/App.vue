<template>
  <div id="app" class="container">
    <header>
      <h1>Financial Transactions</h1>
      <p>Analyze financial transaction data across 3 years</p>

      <nav>
        <RouterLink to="/">Transactions</RouterLink>
        <RouterLink to="/analytics">Analytics</RouterLink>
      </nav>
    </header>
    <main>
      <RouterView />
    </main>
  </div>
</template>

<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router';
</script>

<style scoped>
#app {
  font-family: Arial, sans-serif;
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
}

header {
  background-color: #f5f5f5;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 30px;
  text-align: center;
}

h1 {
  margin: 0 0 10px 0;
  color: #333;
}

p {
  margin: 0;
  color: #666;
}

main {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}
</style>

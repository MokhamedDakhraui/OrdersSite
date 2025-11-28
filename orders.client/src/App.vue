<script setup lang="ts">
import NavigationBar from './components/NavigationBar.vue'
</script>

<template>
  <v-app>
    <NavigationBar></NavigationBar>
    <v-main>
      <v-container fluid>
        <router-view />
      </v-container>
    </v-main>
  </v-app>
</template>

<style scoped></style>

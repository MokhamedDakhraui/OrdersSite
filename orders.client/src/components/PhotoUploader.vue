<script lang="ts" setup>
  import { useUploadFileStore } from '@/stores/uploadFile'
  import { mdiDelete } from '@mdi/js'
  import { watch } from 'vue'

  const photoId = defineModel<string | null>({ required: true })
  const uploadFileStore = useUploadFileStore()

  async function onPhotoChange() {
    try {
      await uploadFileStore.uploadImage()
    } finally {
      photoId.value = uploadFileStore.state.type === 'success' ? uploadFileStore.state.id : null
    }
  }

  watch([photoId], ([photoId]) => {
    if (!photoId) {
      uploadFileStore.reset()
    }
  })

  function onRemoveFile() {
    photoId.value = null
  }
</script>

<template>
  <v-row v-if="uploadFileStore.state.type === 'success'" justify="center">
    <div class="position-relative">
      <v-card class="pa-2" elevation="2" rounded="lg" max-width="240">
        <div class="position-relative">
          <v-img :src="uploadFileStore.downloadUrl"
                 width="200"
                 height="200"
                 contain
                 class="rounded" />

          <v-btn icon
                 variant="flat"
                 color="error"
                 class="position-absolute"
                 style="top: 4px; right: 4px"
                 @click="onRemoveFile">
            <v-icon :icon="mdiDelete" />
          </v-btn>
        </div>
      </v-card>
    </div>
  </v-row>
  <v-file-input v-else
                label="Upload Photo"
                accept="image/*"
                v-model="uploadFileStore.file"
                :error="uploadFileStore.state.type === 'error'"
                :error-messages="uploadFileStore.state.type === 'error' ? uploadFileStore.state.error : ''"
                @change="onPhotoChange"></v-file-input>
</template>

<style scoped>
  .btn-close {
    top: 4px;
    right: 4px;
  }
</style>

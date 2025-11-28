import { getDownloadFileUrl, uploadFile } from "@/api/files-service"
import { acceptHMRUpdate, defineStore } from "pinia"

export type UploadFileState =
  { type: 'idle' } |
  { type: 'loading' } |
  { type: 'success', id: string } |
  { type: 'error', error: string }

export const useUploadFileStore = defineStore('upload-file', {
  state: (): { state: UploadFileState, file: File | null } => ({
    state: { type: 'idle' } as UploadFileState,
    file: null,
  }),
  getters: {
    downloadUrl({ state }) {
      if (state.type === 'success') {
        return getDownloadFileUrl(state.id);
      }
    }
  },
  actions: {
    async uploadImage() {
      if (!this.file) {
        this.setError('Select image');
        return;
      }

      const allowedTypes = ['image/png', 'image/jpeg', 'image/webp', 'image/svg+xml'];
      if (!allowedTypes.includes(this.file.type)) {
        this.setError(`Unsupported image type: ${this.file.type}`);
        this.file = null;
        return;
      }

      const maxSize = 5 * 1024 * 1024
      if (this.file.size > maxSize) {
        this.setError('Image is too large (max 5 MB)');
        this.file = null;
        return;
      }

      return this.uploadFile();
    },
    async uploadFile() {
      if (!this.file) throw new Error('File is required.')

      this.state = { type: 'loading' };

      try {
        const { status, data } = await uploadFile(this.file);
        if (status !== 201 || !data?.id) {
          throw new Error('Missing file id in the response');
        }

        this.state = { type: 'success', id: data.id }
      } catch (err) {
        this.setError(err?.toString() ?? 'Failed to load file');
      }

      this.file = null
    },
    setError(message: string) {
      this.state = {
        type: 'error',
        error: message
      }
    },
    reset() {
      this.state = { type: 'idle' };
    }
  }
})

import.meta.hot?.accept(acceptHMRUpdate(useUploadFileStore, import.meta.hot))

import api from "./api-v1-config";

export interface UploadFileModel {
  id: string
  loading: boolean
}

function getRelativeDownloadUrl(id: string) {
  return `file/${encodeURIComponent(id)}/download`;
}

export function uploadFile(file: File) {
  return api.postForm<{ id: string }>('file', { file });
}

export function getFileMetadata(id: string) {
  return api.get(`file/${encodeURIComponent(id)}`)
}

export function downloadFile(id: string) {
  return api.get<File>(getRelativeDownloadUrl(id))
}

export function getDownloadFileUrl(id: string) {
  return api.getUri({ url: getRelativeDownloadUrl(id) })
}

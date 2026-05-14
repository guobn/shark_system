<template>
  <AppShell>
    <view class="page create-page">
      <view class="create-card">
        <view class="create-form">
          <view class="form-row">
            <view class="form-label">原料名称</view>
            <view class="form-field">
              <input v-model="form.name" class="form-input" placeholder="请输入原料名称" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">原料品种</view>
            <view class="form-field">
              <input v-model="form.variety" class="form-input" placeholder="请输入原料品种" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料类别</view>
            <view class="form-field">
              <input v-model="form.category" class="form-input" placeholder="请输入原料类别" />
            </view>
          </view>

          <view class="form-row form-row--upload">
            <view class="form-label">原料图片</view>
            <view class="form-field">
              <view class="upload-block">
                <view v-if="imagePreviewUrl" class="upload-preview-wrap">
                  <image class="upload-preview" :src="imagePreviewUrl" mode="aspectFill" />
                </view>
                <view v-else class="upload-empty" @click="chooseLocalImage">
                  <text class="upload-plus">+</text>
                </view>

                <view v-if="!imagePreviewUrl" class="upload-tip" @click="chooseLocalImage">
                  点击上传原料图片
                </view>

                <view v-if="imagePreviewUrl" class="upload-actions">
                  <button class="upload-action-btn" plain @click="chooseLocalImage">重新上传</button>
                  <button class="upload-action-btn" plain @click="clearImage">移除图片</button>
                </view>

                <view v-if="isUploading" class="upload-status">图片上传中...</view>
              </view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">待检</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">产地</view>
            <view class="form-field">
              <input v-model="form.originPlace" class="form-input" placeholder="请输入产地" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">规格</view>
            <view class="form-field">
              <input v-model="form.specification" class="form-input" placeholder="例如：10kg/箱" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">采收日期</view>
            <view class="form-field">
              <input v-model="form.harvestDate" class="form-input" placeholder="YYYY-MM-DD" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">入库日期</view>
            <view class="form-field">
              <input v-model="form.inboundDate" class="form-input" placeholder="YYYY-MM-DD" />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label form-label--required">入库数量</view>
            <view class="form-field">
              <input
                v-model="form.inboundQuantity"
                class="form-input"
                type="digit"
                placeholder="请输入入库数量"
              />
            </view>
          </view>

          <view class="create-actions">
            <button class="action-btn action-btn--primary" @click="handleSubmit">新增原料</button>
            <button class="action-btn action-btn--ghost" @click="resetForm">清空</button>
            <button class="action-btn action-btn--ghost" @click="goBackToLedger">返回</button>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import config from '../../utils/config'

const pendingStatus = 1
const imagePreviewUrl = ref('')
const isUploading = ref(false)

const createInitialForm = () => ({
  name: '',
  variety: '',
  category: '',
  imageUrl: '',
  originPlace: '',
  specification: '',
  harvestDate: '',
  inboundDate: '',
  inboundQuantity: ''
})

const form = reactive(createInitialForm())

function chooseLocalImage() {
  uni.chooseImage({
    count: 1,
    sizeType: ['compressed'],
    sourceType: ['album'],
    success: async (res) => {
      const [filePath] = res.tempFilePaths || []
      if (!filePath) {
        return
      }

      imagePreviewUrl.value = filePath
      isUploading.value = true

      try {
        const uploadedUrl = await uploadImage(filePath)
        form.imageUrl = uploadedUrl
        uni.showToast({ title: '图片上传成功', icon: 'success' })
      } catch (error) {
        form.imageUrl = ''
        uni.showToast({ title: error?.message || '图片上传失败', icon: 'none' })
      } finally {
        isUploading.value = false
      }
    }
  })
}

function clearImage() {
  form.imageUrl = ''
  imagePreviewUrl.value = ''
  isUploading.value = false
}

function resetForm() {
  Object.assign(form, createInitialForm())
  imagePreviewUrl.value = ''
  isUploading.value = false
}

function goBackToLedger() {
  uni.redirectTo({ url: '/pages/raw-material/list' })
}

function uploadImage(filePath) {
  const token = uni.getStorageSync('token')

  return new Promise((resolve, reject) => {
    uni.uploadFile({
      url: `${config.API_BASE_URL}/rawmaterials/upload-image`,
      filePath,
      name: 'file',
      header: token ? { Authorization: `Bearer ${token}` } : {},
      success: (res) => {
        let data = res.data

        if (typeof data === 'string') {
          try {
            data = JSON.parse(data)
          } catch {
            reject(new Error('图片上传返回数据格式不正确'))
            return
          }
        }

        if (res.statusCode >= 200 && res.statusCode < 300 && data?.imageUrl) {
          resolve(data.imageUrl)
          return
        }

        reject(data || new Error('图片上传失败'))
      },
      fail: reject
    })
  })
}

async function handleSubmit() {
  if (
    !form.name ||
    !form.variety ||
    !form.category ||
    !form.originPlace ||
    !form.specification ||
    !form.harvestDate ||
    !form.inboundDate ||
    !form.inboundQuantity
  ) {
    uni.showToast({ title: '请填写完整原料信息', icon: 'none' })
    return
  }

  if (imagePreviewUrl.value && !form.imageUrl) {
    uni.showToast({ title: '图片还未上传完成，请稍后再提交', icon: 'none' })
    return
  }

  const isHarvestDateValid = isValidDateInput(form.harvestDate)
  const isInboundDateValid = isValidDateInput(form.inboundDate)

  if (!isHarvestDateValid && !isInboundDateValid) {
    uni.showToast({ title: '采收日期和入库日期格式错误，请使用 yyyy-MM-dd 格式', icon: 'none' })
    return
  }

  if (!isHarvestDateValid) {
    uni.showToast({ title: '采收日期格式错误，请使用 yyyy-MM-dd 格式', icon: 'none' })
    return
  }

  if (!isInboundDateValid) {
    uni.showToast({ title: '入库日期格式错误，请使用 yyyy-MM-dd 格式', icon: 'none' })
    return
  }

  if (toTime(form.inboundDate) < toTime(form.harvestDate)) {
    uni.showToast({ title: '入库日期不能早于采收日期', icon: 'none' })
    return
  }

  try {
    await request({
      url: '/rawmaterials',
      method: 'POST',
      data: {
        ...form,
        inboundQuantity: Number(form.inboundQuantity),
        status: pendingStatus
      }
    })

    uni.showToast({ title: '新增成功', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/raw-material/list' })
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '新增失败', icon: 'none' })
  }
}

function isValidDateInput(value) {
  if (typeof value !== 'string') {
    return false
  }

  const trimmed = value.trim()
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(trimmed)
  if (!match) {
    return false
  }

  const year = Number(match[1])
  const month = Number(match[2])
  const day = Number(match[3])
  const date = new Date(year, month - 1, day)

  return (
    date.getFullYear() === year &&
    date.getMonth() === month - 1 &&
    date.getDate() === day
  )
}

function toTime(value) {
  const time = new Date(value).getTime()
  return Number.isNaN(time) ? 0 : time
}
</script>

<style lang="scss">
.create-page {
  padding: 12rpx 0 40rpx;
}

.create-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
  padding: 56rpx 72rpx 64rpx;
}

.create-form {
  max-width: 1040rpx;
  margin: 0 auto;
}

.form-row {
  display: flex;
  align-items: center;
  margin-bottom: 42rpx;
}

.form-row--upload {
  align-items: flex-start;
}

.form-label {
  width: 180rpx;
  flex-shrink: 0;
  color: #3f3f46;
  font-size: 32rpx;
  font-weight: 600;
  text-align: right;
  padding-right: 26rpx;
  box-sizing: border-box;
}

.form-label--required::before {
  content: '*';
  color: #ef4444;
  margin-right: 8rpx;
}

.form-field {
  flex: 1;
  min-width: 0;
}

.form-input {
  width: 100%;
  height: 76rpx;
  padding: 0 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.form-input--readonly {
  display: flex;
  align-items: center;
  color: #27272a;
  background: #d4d4d8;
  border-color: #a1a1aa;
}

.upload-block {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
}

.upload-empty,
.upload-preview {
  width: 128rpx;
  height: 128rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
}

.upload-empty {
  display: flex;
  align-items: center;
  justify-content: center;
}

.upload-plus {
  color: #4b5563;
  font-size: 60rpx;
  line-height: 1;
}

.upload-preview-wrap {
  width: 128rpx;
  height: 128rpx;
}

.upload-tip {
  margin-top: 20rpx;
  color: #6b7280;
  font-size: 28rpx;
}

.upload-actions {
  margin-top: 18rpx;
  display: flex;
  align-items: center;
  gap: 12rpx;
}

.upload-action-btn {
  min-width: 120rpx;
  height: 50rpx;
  line-height: 50rpx;
  padding: 0 14rpx;
  border: 2rpx solid #d4d4d8;
  border-radius: 8rpx;
  color: #52525b;
  font-size: 22rpx;
  background: #ffffff;
}

.upload-status {
  margin-top: 14rpx;
  color: #ea580c;
  font-size: 24rpx;
}

.create-actions {
  margin-top: 58rpx;
  display: flex;
  justify-content: center;
  flex-wrap: wrap;
  gap: 28rpx;
}

.action-btn {
  min-width: 220rpx;
  height: 78rpx;
  line-height: 78rpx;
  border-radius: 10rpx;
  font-size: 30rpx;
  font-weight: 600;
}

.action-btn--primary {
  background: #f97316;
  color: #ffffff;
}

.action-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

@media screen and (max-width: 960px) {
  .create-card {
    padding: 36rpx 28rpx 44rpx;
  }

  .form-row {
    flex-direction: column;
    align-items: stretch;
    margin-bottom: 28rpx;
  }

  .form-label {
    width: 100%;
    text-align: left;
    padding-right: 0;
    margin-bottom: 14rpx;
    font-size: 28rpx;
  }

  .upload-actions,
  .create-actions {
    flex-direction: column;
    gap: 18rpx;
  }

  .upload-action-btn,
  .action-btn {
    width: 100%;
  }
}
</style>

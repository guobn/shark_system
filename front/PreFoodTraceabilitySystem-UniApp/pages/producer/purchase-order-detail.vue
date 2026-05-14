<template>
  <AppShell>
    <view class="page detail-page">
      <view v-if="detail.id" class="detail-card">
        <view class="detail-form">
          <view class="form-row">
            <view class="form-label">订单号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.orderNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">供应商账号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.supplierAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">供应商名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.supplierName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.rawMaterialBatchNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.rawMaterialName) }}</view>
            </view>
          </view>

          <view class="form-row form-row--image">
            <view class="form-label">原料图片</view>
            <view class="form-field">
              <view v-if="resolvedImageUrl" class="detail-image-wrap">
                <image class="detail-image" :src="resolvedImageUrl" mode="aspectFill" />
              </view>
              <view v-else class="form-input form-input--readonly">暂无图片</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">采购数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.orderQuantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">交付日期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(detail.expectedDeliveryDate) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">订单状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ getPurchaseOrderStatusText(detail.status) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">运输条件</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.transportRequirement) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">创建时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.createdAt) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">更新时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.updatedAt) }}</view>
            </view>
          </view>

          <view class="detail-actions">
            <button class="action-btn action-btn--ghost" @click="goBack">返回订单列表</button>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { computed, reactive } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import config from '../../utils/config'
import { getPurchaseOrderStatusText } from '../../utils/purchase'

const detail = reactive({})
let orderId = ''

const resolvedImageUrl = computed(() => {
  const imageUrl = detail.imageUrl
  if (!imageUrl) {
    return ''
  }

  if (/^https?:\/\//i.test(imageUrl)) {
    return imageUrl
  }

  const apiOrigin = config.API_BASE_URL.replace(/\/api\/?$/, '')
  return `${apiOrigin}${imageUrl.startsWith('/') ? imageUrl : `/${imageUrl}`}`
})

onLoad((options) => {
  orderId = options.id || ''
  loadDetail()
})

async function loadDetail() {
  if (!orderId) return
  try {
    const result = await request({ url: `/producerprocurement/orders/${orderId}` })
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载订单详情失败', icon: 'none' })
  }
}

function displayText(value) {
  return value === null || value === undefined || value === '' ? '-' : String(value)
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}

function formatDateTime(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}

function goBack() {
  uni.redirectTo({ url: '/pages/producer/purchase-orders' })
}
</script>

<style lang="scss">
.detail-page {
  padding: 12rpx 0 40rpx;
}

.detail-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
  padding: 56rpx 72rpx 64rpx;
}

.detail-form {
  max-width: 1040rpx;
  margin: 0 auto;
}

.form-row {
  display: flex;
  align-items: center;
  margin-bottom: 42rpx;
}

.form-row--textarea,
.form-row--image {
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

.form-field {
  flex: 1;
  min-width: 0;
}

.form-input {
  width: 100%;
  min-height: 76rpx;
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

.form-textarea {
  width: 100%;
  min-height: 180rpx;
  padding: 22rpx 24rpx;
  border: 2rpx solid #eceef2;
  background: #ffffff;
  box-sizing: border-box;
  color: #1f2937;
  font-size: 28rpx;
}

.form-textarea--readonly {
  color: #27272a;
  background: #d4d4d8;
  border-color: #a1a1aa;
}

.detail-image-wrap {
  width: 180rpx;
  height: 180rpx;
  border-radius: 16rpx;
  overflow: hidden;
  border: 2rpx solid #eceef2;
  background: #f8fafc;
}

.detail-image {
  width: 100%;
  height: 100%;
}

.detail-actions {
  margin-top: 58rpx;
  display: flex;
  justify-content: center;
}

.action-btn {
  min-width: 220rpx;
  height: 78rpx;
  line-height: 78rpx;
  border-radius: 10rpx;
  font-size: 30rpx;
  font-weight: 600;
}

.action-btn--ghost {
  border: 2rpx solid #d4d4d8;
  background: #ffffff;
  color: #52525b;
}

@media screen and (max-width: 960px) {
  .detail-card {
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

  .detail-image-wrap,
  .action-btn {
    width: 100%;
  }
}
</style>

<template>
  <AppShell>
    <view class="page detail-page">
      <view v-if="detail.id" class="detail-card">
        <view class="detail-form">
          <view class="form-row">
            <view class="form-label">批次号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.batchNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.name) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">品种</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.variety) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">分类</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.category) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产地</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.originPlace) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">规格</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.specification) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.quantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ getRawMaterialStatusText(detail.status) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">农残检测报告</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.pesticideTestReport) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">存储条件</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.storageCondition) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">保质期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.shelfLife) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">入库时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(detail.receivedAt) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">描述说明</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.description) }}</view>
            </view>
          </view>

          <view class="detail-actions">
            <button class="action-btn action-btn--ghost" @click="goBack">返回列表</button>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { reactive } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'
import { getRawMaterialStatusText } from '../../utils/rawMaterial'

const detail = reactive({})
let stockId = ''

onLoad((options) => {
  stockId = options.id || ''
  loadDetail()
})

async function loadDetail() {
  if (!stockId) return
  try {
    const result = await request({ url: `/producerwarehouse/raw-materials/${stockId}` })
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载详情失败', icon: 'none' })
  }
}

function displayText(value) {
  if (value === null || value === undefined || value === '') {
    return '-'
  }
  return String(value)
}

function formatDate(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}

function goBack() {
  uni.redirectTo({ url: '/pages/producer/warehouse' })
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

.form-row--textarea {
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

  .action-btn {
    width: 100%;
  }
}
</style>

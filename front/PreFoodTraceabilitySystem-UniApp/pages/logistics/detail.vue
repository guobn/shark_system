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
            <view class="form-label">物流阶段</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.stageName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">物流单号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.logisticsNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">{{ detail.itemTypeLabel || '货品名称' }}</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.itemName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">批次号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.batchNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.quantity) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">运输要求</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.transportRequirement) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">车辆信息</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.vehicleInfo) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">司机名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.driverName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">联系电话</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.contactPhone) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">出厂检验</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.factoryInspectionReport) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">发货方</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.fromAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">收货方</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.toAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ getShipmentStatusText(detail.status) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">发货时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.shippedAt) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">收货时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.receivedAt) }}</view>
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
import { getShipmentStatusText } from '../../utils/shipment'

const detail = reactive({})
let shipmentId = ''
let stageType = ''

onLoad((options) => {
  shipmentId = options.id || ''
  stageType = options.stageType || ''
  loadDetail()
})

async function loadDetail() {
  if (!shipmentId || !stageType) return

  try {
    const result = await request({ url: `/logistics/shipments/${stageType}/${shipmentId}` })
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载物流详情失败', icon: 'none' })
  }
}

function displayText(value) {
  return value === null || value === undefined || value === '' ? '-' : String(value)
}

function formatDateTime(value) {
  return value ? String(value).replace('T', ' ').slice(0, 19) : '-'
}

function goBack() {
  uni.redirectTo({ url: '/pages/logistics/index' })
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

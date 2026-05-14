<template>
  <AppShell>
    <view class="page detail-page">
      <view v-if="detail.id" class="detail-card">
        <view class="detail-form">
          <view class="form-row">
            <view class="form-label">生产批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productionBatchNumber) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productName) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">商品规格</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productSpecification) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产商账号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.producerAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">销售商账号</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.sellerAccount) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">产品状态</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ getProductStatusText(detail.status) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.productionQuantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">当前库存数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.quantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产日期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(detail.productionDate) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">销售入库时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.receivedAt) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">原料使用明细</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.sourceRawMaterialBatchNumber) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">加工流程</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.processFlow) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">设备信息</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.equipmentInfo) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">生产环境</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.productionEnvironment) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">保质期</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">
                {{ formatShelfLifeRange(detail.inboundTime, detail.shelfLife) }}
              </view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">加工时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.processTime) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">操作人员</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.operatorName) }}</view>
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">质检报告</view>
            <view class="form-field">
              <view class="form-textarea form-textarea--readonly">{{ displayText(detail.qualityInspectionReport) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">实际入库数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ displayText(detail.actualInboundQuantity) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">生产入库时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDateTime(detail.inboundTime) }}</view>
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
import { getProductStatusText } from '../../utils/product'

const detail = reactive({})
let stockId = ''

onLoad((options) => {
  stockId = options.id || ''
  loadDetail()
})

async function loadDetail() {
  if (!stockId) return
  try {
    const result = await request({ url: `/sellerwarehouse/products/${stockId}` })
    Object.keys(detail).forEach((key) => delete detail[key])
    Object.assign(detail, result)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载详情失败', icon: 'none' })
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

function formatShelfLifeRange(inboundTime, shelfLife) {
  if (!inboundTime || shelfLife === null || shelfLife === undefined || shelfLife === '') {
    return displayText(shelfLife)
  }

  const startDate = parseDate(inboundTime)
  if (!startDate) {
    return displayText(shelfLife)
  }

  const matchedDays = String(shelfLife).match(/\d+/)
  if (!matchedDays) {
    return displayText(shelfLife)
  }

  const shelfLifeDays = Number(matchedDays[0])
  if (!Number.isFinite(shelfLifeDays) || shelfLifeDays < 0) {
    return displayText(shelfLife)
  }

  const endDate = new Date(startDate)
  endDate.setDate(endDate.getDate() + shelfLifeDays)

  return `${formatRangeDate(startDate)}-${formatRangeDate(endDate)}`
}

function parseDate(value) {
  const text = String(value || '').trim()
  if (!text) {
    return null
  }

  const normalized = text.includes('T') ? text : `${text}T00:00:00`
  const date = new Date(normalized)
  return Number.isNaN(date.getTime()) ? null : date
}

function formatRangeDate(value) {
  const date = value instanceof Date ? value : parseDate(value)
  if (!date) {
    return '-'
  }

  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}.${month}.${day}`
}

function goBack() {
  uni.redirectTo({ url: '/pages/seller/warehouse' })
}
</script>

<style lang="scss" scoped>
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

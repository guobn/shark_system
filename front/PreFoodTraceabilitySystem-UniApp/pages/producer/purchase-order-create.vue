<template>
  <AppShell>
    <view class="page create-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">创建采购订单</view>
          <view class="toolbar-title__sub">确认原料信息后填写采购数量与交付要求</view>
        </view>
      </view>

      <view class="business-card business-card--form">
        <view class="business-form">
          <view class="form-row">
            <view class="form-label">供应商</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.supplierName }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料批次</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.rawMaterialBatchNumber }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料名称</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.rawMaterialName }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">原料规格</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.rawMaterialSpecification }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">可采购数量</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ form.currentQuantity }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">入库时间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">{{ formatDate(form.inboundDate) }}</view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">保质期区间</view>
            <view class="form-field">
              <view class="form-input form-input--readonly">
                {{ formatShelfLifeRange(form.harvestDate, form.shelfLife) }}
              </view>
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">采购数量</view>
            <view class="form-field">
              <input
                v-model="form.orderQuantity"
                class="form-input"
                type="digit"
                placeholder="请输入采购数量"
              />
            </view>
          </view>

          <view class="form-row">
            <view class="form-label">期望交付日期</view>
            <view class="form-field">
              <input
                v-model="form.expectedDeliveryDate"
                class="form-input"
                placeholder="YYYY-MM-DD"
              />
            </view>
          </view>

          <view class="form-row form-row--textarea">
            <view class="form-label">运输要求</view>
            <view class="form-field">
              <textarea
                v-model="form.transportRequirement"
                class="form-textarea"
                placeholder="请输入运输要求"
              />
            </view>
          </view>
        </view>

        <view class="form-actions">
          <button class="action-btn action-btn--primary" @click="submitOrder">提交订单</button>
          <button class="action-btn action-btn--ghost" @click="goBack">返回原料采购</button>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onLoad } from '@dcloudio/uni-app'
import { reactive } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const form = reactive({
  supplierUserId: '',
  rawMaterialBatchId: '',
  supplierName: '',
  rawMaterialBatchNumber: '',
  rawMaterialName: '',
  rawMaterialSpecification: '',
  currentQuantity: '',
  inboundDate: '',
  harvestDate: '',
  shelfLife: '',
  orderQuantity: '',
  expectedDeliveryDate: '',
  transportRequirement: ''
})

onLoad((options) => {
  form.supplierUserId = options.supplierUserId || ''
  form.rawMaterialBatchId = options.rawMaterialBatchId || ''
  form.supplierName = decodeURIComponent(options.supplierName || '')
  form.rawMaterialBatchNumber = decodeURIComponent(options.batchNumber || '')
  form.rawMaterialName = decodeURIComponent(options.name || '')
  form.rawMaterialSpecification = decodeURIComponent(options.specification || '')
  form.currentQuantity = decodeURIComponent(options.currentQuantity || '')
  form.inboundDate = decodeURIComponent(options.inboundDate || '')
  form.harvestDate = decodeURIComponent(options.harvestDate || '')
  form.shelfLife = decodeURIComponent(options.shelfLife || '')
})

async function submitOrder() {
  if (!form.supplierUserId || !form.rawMaterialBatchId || !form.orderQuantity || !form.expectedDeliveryDate) {
    uni.showToast({ title: '请填写完整采购信息', icon: 'none' })
    return
  }

  const deliveryDate = parseDate(form.expectedDeliveryDate)
  const inboundDate = parseDate(form.inboundDate)
  const shelfLifeEndDate = getShelfLifeEndDate(form.harvestDate, form.shelfLife)

  if (!deliveryDate) {
    uni.showToast({ title: '请输入正确的期望交付日期', icon: 'none' })
    return
  }

  if (inboundDate && deliveryDate <= inboundDate) {
    uni.showToast({ title: '期望交付日期必须晚于入库日期', icon: 'none' })
    return
  }

  if (shelfLifeEndDate && deliveryDate > shelfLifeEndDate) {
    uni.showToast({ title: `期望交付日期不能晚于${formatDate(shelfLifeEndDate)}`, icon: 'none' })
    return
  }

  try {
    await request({
      url: '/producerprocurement/orders',
      method: 'POST',
      data: {
        supplierUserId: form.supplierUserId,
        rawMaterialBatchId: form.rawMaterialBatchId,
        orderQuantity: Number(form.orderQuantity),
        expectedDeliveryDate: buildDateTime(form.expectedDeliveryDate),
        transportRequirement: form.transportRequirement.trim()
      }
    })

    uni.showToast({ title: '下单成功', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/producer/purchase-orders' })
    }, 800)
  } catch (error) {
    uni.showToast({ title: error?.message || '下单失败', icon: 'none' })
  }
}

function goBack() {
  uni.redirectTo({ url: '/pages/producer/procurement' })
}

function buildDateTime(value) {
  const text = String(value || '').trim()
  if (!text) return ''
  if (text.includes('T')) return text
  return `${text}T00:00:00`
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : ''
}

function parseDate(value) {
  const text = String(value || '').trim()
  if (!text) return null
  const normalized = text.includes('T') ? text : `${text}T00:00:00`
  const date = new Date(normalized)
  return Number.isNaN(date.getTime()) ? null : date
}

function formatShelfLifeRange(harvestDate, shelfLife) {
  if (!harvestDate || shelfLife === null || shelfLife === undefined || shelfLife === '') {
    return ''
  }

  const startDate = new Date(harvestDate)
  if (Number.isNaN(startDate.getTime())) {
    return String(shelfLife)
  }

  const matchedDays = String(shelfLife).match(/\d+/)
  if (!matchedDays) {
    return String(shelfLife)
  }

  const days = Number(matchedDays[0])
  if (!Number.isFinite(days)) {
    return String(shelfLife)
  }

  const endDate = new Date(startDate)
  endDate.setDate(endDate.getDate() + days)

  return `${formatDotDate(startDate)}-${formatDotDate(endDate)}`
}

function getShelfLifeEndDate(harvestDate, shelfLife) {
  const startDate = parseDate(harvestDate)
  if (!startDate || shelfLife === null || shelfLife === undefined || shelfLife === '') {
    return null
  }

  const matchedDays = String(shelfLife).match(/\d+/)
  if (!matchedDays) {
    return null
  }

  const days = Number(matchedDays[0])
  if (!Number.isFinite(days)) {
    return null
  }

  const endDate = new Date(startDate)
  endDate.setDate(endDate.getDate() + days)
  return endDate
}

function formatDotDate(value) {
  const date = value instanceof Date ? value : new Date(value)
  if (Number.isNaN(date.getTime())) return ''
  return `${date.getFullYear()}.${date.getMonth() + 1}.${date.getDate()}`
}
</script>

<style lang="scss">
.create-page {
  padding: 12rpx 0 40rpx;
}

.business-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.business-card + .business-card {
  margin-top: 24rpx;
}

.business-card--toolbar {
  padding: 42rpx 46rpx 36rpx;
}

.toolbar-title__main {
  color: #18181b;
  font-size: 38rpx;
  font-weight: 700;
}

.toolbar-title__sub {
  margin-top: 10rpx;
  color: #71717a;
  font-size: 24rpx;
}

.business-card--form {
  overflow: hidden;
  padding: 40rpx 0 0;
}

.business-form {
  padding: 0 36rpx;
}

.form-row {
  display: flex;
  align-items: center;
  margin-bottom: 36rpx;
}

.form-row--textarea {
  align-items: flex-start;
}

.form-label {
  width: 180rpx;
  flex-shrink: 0;
  color: #3f3f46;
  font-size: 30rpx;
  font-weight: 600;
  text-align: right;
  padding-right: 26rpx;
  box-sizing: border-box;
}

.form-field {
  flex: 1;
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

.form-actions {
  margin-top: 18rpx;
  padding: 0 36rpx 38rpx;
  display: flex;
  justify-content: center;
  gap: 24rpx;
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
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .form-row {
    flex-direction: column;
    align-items: stretch;
  }

  .form-label {
    width: 100%;
    text-align: left;
    padding-right: 0;
    margin-bottom: 14rpx;
  }

  .form-actions {
    flex-direction: column;
    gap: 18rpx;
  }

  .action-btn {
    width: 100%;
  }
}
</style>

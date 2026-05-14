<template>
  <AppShell>
    <view class="page create-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">新增产品</view>
          <view class="toolbar-title__sub">选择原料并填写使用数量，系统会自动生成生产批次号。</view>
        </view>
      </view>

      <view class="create-layout">
        <view class="business-card create-panel">
          <view class="section-title">可用原料</view>
          <view v-if="rawStocks.length === 0" class="empty-block">暂无可用原料</view>
          <view v-for="item in rawStocks" :key="item.id" class="raw-stock-item">
            <view class="raw-stock-meta">
              <view class="raw-stock-name">{{ item.name }}</view>
              <view class="raw-stock-batch">批次号：{{ item.batchNumber }}</view>
              <view class="raw-stock-qty">可用数量：{{ item.quantity }}</view>
            </view>
            <button class="table-op-btn table-op-btn--primary" @click="openUsageModal(item)">使用</button>
          </view>
        </view>

        <view class="business-card create-panel">
          <view class="section-title">产品信息</view>
          <view class="business-form">
            <view class="form-row form-row--start">
              <view class="form-label">原料批次</view>
              <view class="form-field">
                <view v-if="form.materials.length === 0" class="selected-empty">请先从左侧选择原料</view>
                <view v-for="item in form.materials" :key="item.id" class="selected-material">
                  <view class="selected-material__head">
                    <view class="selected-material__title">{{ item.name }} / {{ item.batchNumber }}</view>
                    <text class="selected-material__remove" @click="removeMaterial(item.id)">移除</text>
                  </view>
                  <view class="selected-material__desc">使用数量：{{ item.usedQuantity }}</view>
                </view>
              </view>
            </view>

            <view class="form-row">
              <view class="form-label">产品名称</view>
              <view class="form-field">
                <input v-model="form.productName" class="form-input" placeholder="请输入产品名称" />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label">产品规格</view>
              <view class="form-field">
                <input v-model="form.productSpecification" class="form-input" placeholder="请输入产品规格" />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label">开始生产日期</view>
              <view class="form-field">
                <input v-model="form.productionDate" class="form-input" placeholder="YYYY-MM-DD" />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label">预估生产数量</view>
              <view class="form-field">
                <input
                  v-model="form.productionQuantity"
                  class="form-input"
                  type="digit"
                  placeholder="请输入预估生产数量"
                />
              </view>
            </view>

            <view class="form-row">
              <view class="form-label">产品状态</view>
              <view class="form-field">
                <view class="form-input form-input--readonly">待生产</view>
              </view>
            </view>
          </view>

          <view class="form-actions">
            <button class="action-btn action-btn--ghost" @click="goBack">返回</button>
            <button class="action-btn action-btn--primary" @click="createBatch">添加产品</button>
          </view>
        </view>
      </view>

      <view v-if="showUsageModal" class="modal-mask" @click="closeUsageModal">
        <view class="modal-card" @click.stop>
          <view class="modal-header">
            <view class="modal-title">填写原料使用数量</view>
            <view class="modal-close" @click="closeUsageModal">×</view>
          </view>

          <view class="business-form">
            <view class="form-row">
              <view class="form-label">原料名称</view>
              <view class="form-field">
                <view class="form-input form-input--readonly">{{ pendingMaterial?.name || '-' }}</view>
              </view>
            </view>
            <view class="form-row">
              <view class="form-label">批次号</view>
              <view class="form-field">
                <view class="form-input form-input--readonly">{{ pendingMaterial?.batchNumber || '-' }}</view>
              </view>
            </view>
            <view class="form-row">
              <view class="form-label">可用数量</view>
              <view class="form-field">
                <view class="form-input form-input--readonly">{{ pendingMaterial?.quantity ?? '-' }}</view>
              </view>
            </view>
            <view class="form-row">
              <view class="form-label">使用数量</view>
              <view class="form-field">
                <input v-model="pendingUsedQuantity" class="form-input" type="digit" placeholder="请输入使用数量" />
              </view>
            </view>
          </view>

          <view class="form-actions">
            <button class="action-btn action-btn--ghost" @click="closeUsageModal">取消</button>
            <button class="action-btn action-btn--primary" @click="confirmUsage">确认使用</button>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { reactive, ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const rawStocks = ref([])
const showUsageModal = ref(false)
const pendingMaterial = ref(null)
const pendingUsedQuantity = ref('')
const form = reactive({
  materials: [],
  productName: '',
  productSpecification: '',
  productionDate: '',
  productionQuantity: ''
})

onShow(() => {
  loadRawStocks()
})

async function loadRawStocks() {
  try {
    const result = await request({ url: '/producerwarehouse/raw-materials' })
    rawStocks.value = result.filter((item) => Number(item.quantity) > 0)
  } catch (error) {
    uni.showToast({ title: error?.message || '加载原料库存失败', icon: 'none' })
  }
}

function openUsageModal(item) {
  pendingMaterial.value = item
  const existing = form.materials.find((material) => material.id === item.id)
  pendingUsedQuantity.value = existing ? String(existing.usedQuantity) : ''
  showUsageModal.value = true
}

function closeUsageModal() {
  showUsageModal.value = false
  pendingMaterial.value = null
  pendingUsedQuantity.value = ''
}

function confirmUsage() {
  if (!pendingMaterial.value) {
    return
  }

  const quantity = Number(pendingUsedQuantity.value)
  if (!quantity || quantity <= 0) {
    uni.showToast({ title: '请输入有效的使用数量', icon: 'none' })
    return
  }

  if (quantity > Number(pendingMaterial.value.quantity)) {
    uni.showToast({ title: '使用数量不能超过可用数量', icon: 'none' })
    return
  }

  const existing = form.materials.find((material) => material.id === pendingMaterial.value.id)
  if (existing) {
    existing.usedQuantity = quantity
  } else {
    form.materials.push({
      id: pendingMaterial.value.id,
      name: pendingMaterial.value.name,
      batchNumber: pendingMaterial.value.batchNumber,
      availableQuantity: pendingMaterial.value.quantity,
      usedQuantity: quantity
    })
  }

  closeUsageModal()
}

function removeMaterial(id) {
  form.materials = form.materials.filter((item) => item.id !== id)
}

async function createBatch() {
  if (
    form.materials.length === 0 ||
    !form.productName ||
    !form.productSpecification ||
    !form.productionDate ||
    !form.productionQuantity
  ) {
    uni.showToast({ title: '请填写完整产品信息并选择原料', icon: 'none' })
    return
  }

  const exceedMaterial = form.materials.find((item) => Number(item.usedQuantity) > Number(item.availableQuantity))
  if (exceedMaterial) {
    uni.showToast({ title: '原料使用数量不能超过可用数量', icon: 'none' })
    return
  }

  try {
    await request({
      url: '/production/batches',
      method: 'POST',
      data: {
        materialUsages: form.materials.map((item) => ({
          sourceStockId: item.id,
          usedQuantity: Number(item.usedQuantity)
        })),
        productName: form.productName,
        productSpecification: form.productSpecification,
        productionDate: form.productionDate,
        productionQuantity: Number(form.productionQuantity)
      }
    })

    uni.showToast({ title: '添加成功', icon: 'success' })
    setTimeout(() => {
      uni.redirectTo({ url: '/pages/production/batches' })
    }, 600)
  } catch (error) {
    uni.showToast({ title: error?.message || '添加失败', icon: 'none' })
  }
}

function goBack() {
  uni.redirectTo({ url: '/pages/production/batches' })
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

.create-layout {
  margin-top: 24rpx;
  display: grid;
  grid-template-columns: 0.95fr 1.25fr;
  gap: 24rpx;
}

.create-panel {
  padding: 34rpx 36rpx 38rpx;
}

.section-title {
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
  margin-bottom: 24rpx;
}

.empty-block,
.selected-empty {
  padding: 28rpx 0;
  color: #a1a1aa;
  font-size: 26rpx;
}

.raw-stock-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20rpx;
  padding: 22rpx 0;
  border-bottom: 2rpx solid #f1f5f9;
}

.raw-stock-item:last-child {
  border-bottom: none;
}

.raw-stock-meta {
  min-width: 0;
}

.raw-stock-name {
  color: #18181b;
  font-size: 28rpx;
  font-weight: 600;
}

.raw-stock-batch,
.raw-stock-qty,
.selected-material__desc {
  margin-top: 8rpx;
  color: #71717a;
  font-size: 24rpx;
}

.business-form {
  display: flex;
  flex-direction: column;
  gap: 24rpx;
}

.form-row {
  display: flex;
  align-items: center;
}

.form-row--start {
  align-items: flex-start;
}

.form-label {
  width: 220rpx;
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

.selected-material {
  padding: 20rpx;
  border-radius: 18rpx;
  background: #fcfcfd;
  border: 2rpx solid #eceef2;
}

.selected-material + .selected-material {
  margin-top: 16rpx;
}

.selected-material__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20rpx;
}

.selected-material__title {
  color: #18181b;
  font-size: 26rpx;
  font-weight: 600;
}

.selected-material__remove {
  color: #dc2626;
  font-size: 24rpx;
}

.table-op-btn,
.action-btn {
  border-radius: 10rpx;
  font-weight: 600;
}

.modal-mask {
  position: fixed;
  inset: 0;
  z-index: 1000;
  background: rgba(15, 23, 42, 0.35);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 30rpx;
  box-sizing: border-box;
}

.modal-card {
  width: 100%;
  max-width: 900rpx;
  background: #ffffff;
  border-radius: 24rpx;
  padding: 36rpx;
  box-sizing: border-box;
}

.modal-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 28rpx;
}

.modal-title {
  color: #18181b;
  font-size: 34rpx;
  font-weight: 700;
}

.modal-close {
  width: 60rpx;
  height: 60rpx;
  line-height: 56rpx;
  text-align: center;
  border-radius: 50%;
  background: #f4f4f5;
  color: #52525b;
  font-size: 40rpx;
}

.table-op-btn {
  min-width: 112rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.table-op-btn--primary,
.action-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

.form-actions {
  margin-top: 32rpx;
  display: flex;
  justify-content: center;
  gap: 24rpx;
}

.action-btn {
  min-width: 220rpx;
  height: 78rpx;
  line-height: 78rpx;
  font-size: 30rpx;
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

  .create-layout {
    grid-template-columns: 1fr;
  }

  .modal-card {
    padding: 26rpx;
  }

  .create-panel {
    padding: 26rpx 24rpx 32rpx;
  }

  .raw-stock-item,
  .form-row,
  .form-actions,
  .selected-material__head {
    flex-direction: column;
    align-items: stretch;
  }

  .form-label {
    width: 100%;
    text-align: left;
    padding-right: 0;
    margin-bottom: 12rpx;
  }
}
</style>

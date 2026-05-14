<template>
  <AppShell>
    <view class="page production-page">
      <view class="business-card business-card--toolbar">
        <view class="toolbar-main">
          <view class="toolbar-title">
            <view class="toolbar-title__main">生产批次信息</view>
            <view class="toolbar-title__sub">展示生产批次信息与状态，并支持进入新增产品页面。</view>
          </view>
          <button class="toolbar-btn toolbar-btn--primary" @click="goCreatePage">新增产品</button>
        </view>
      </view>

      <view class="business-card business-card--table">
        <view class="section-title">生产批次列表</view>
        <view class="table-panel">
          <view class="table-head batch-table">
            <view>生产批次</view>
            <view>商品名称</view>
            <view>商品规格</view>
            <view>原料批次</view>
            <view>开始生产日期</view>
            <view>预估生产数量</view>
            <view>状态</view>
            <view class="ops-head">操作</view>
          </view>

          <view v-if="batches.length === 0" class="table-row batch-table">
            <view class="table-cell--strong">暂无生产批次</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view v-for="item in batches" :key="item.id" class="table-row batch-table">
            <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
            <view>{{ item.productName }}</view>
            <view>{{ item.productSpecification }}</view>
            <view>{{ item.sourceRawMaterialBatchNumber || '-' }}</view>
            <view>{{ formatDate(item.productionDate) }}</view>
            <view>{{ item.productionQuantity }}</view>
            <view>{{ getProductionStageText(item.status) }}</view>
            <view class="table-ops table-ops--single">
              <button
                v-if="item.status === 2"
                class="table-op-btn table-op-btn--primary"
                @click="goProcessInfoPage(item)"
              >
                完成生产
              </button>
              <button v-else-if="item.status === 1" class="table-op-btn table-op-btn--disabled" disabled>
                待生产
              </button>
              <button v-else-if="item.status === 3" class="table-op-btn table-op-btn--disabled" disabled>
                待审核
              </button>
              <button v-else class="table-op-btn table-op-btn--disabled" disabled>
                已完成
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>
  </AppShell>
</template>

<script setup>
import { onShow } from '@dcloudio/uni-app'
import { ref } from 'vue'
import AppShell from '../../components/AppShell.vue'
import { request } from '../../utils/request'

const batches = ref([])

onShow(() => {
  loadBatches()
})

async function loadBatches() {
  try {
    batches.value = await request({ url: '/production/batches' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载生产批次失败', icon: 'none' })
  }
}

function goCreatePage() {
  uni.navigateTo({ url: '/pages/production/create' })
}

function goProcessInfoPage(item) {
  const query = [
    `id=${encodeURIComponent(item.id || '')}`,
    `productionBatchNumber=${encodeURIComponent(item.productionBatchNumber || '')}`,
    `productName=${encodeURIComponent(item.productName || '')}`,
    `productionDate=${encodeURIComponent(item.productionDate || '')}`
  ].join('&')

  uni.navigateTo({
    url: `/pages/production/process-info?${query}`
  })
}

function getProductionStageText(status) {
  if (status === 1) return '待生产'
  if (status === 2) return '生产中'
  if (status === 3) return '待审核'
  if (status === 4) return '合格入库'
  if (status === 5) return '审核未通过'
  return '-'
}

function formatDate(value) {
  return value ? String(value).slice(0, 10) : '-'
}
</script>

<style lang="scss">
.production-page {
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

.toolbar-main {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24rpx;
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

.business-card--table {
  overflow: hidden;
  padding: 34rpx 0 0;
}

.section-title {
  padding: 0 36rpx 26rpx;
  color: #18181b;
  font-size: 32rpx;
  font-weight: 700;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.batch-table {
  grid-template-columns: 1.15fr 1fr 1fr 1.3fr 1fr 1fr 0.8fr 0.95fr;
}

.table-head,
.table-row {
  padding-left: 26rpx;
  padding-right: 26rpx;
}

.table-head {
  background: #fcfcfd;
}

.table-row {
  min-height: 100rpx;
}

.table-ops--single {
  justify-content: center;
  width: fit-content;
  justify-self: center;
}

.ops-head {
  justify-self: center;
}

.toolbar-btn,
.table-op-btn {
  border-radius: 10rpx;
  font-weight: 600;
}

.toolbar-btn {
  min-width: 168rpx;
  height: 76rpx;
  line-height: 76rpx;
  padding: 0 24rpx;
  font-size: 28rpx;
}

.toolbar-btn--primary {
  background: #f97316;
  color: #ffffff;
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

.table-op-btn--primary {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

.table-op-btn--disabled {
  border-color: #e4e4e7;
  background: #f4f4f5;
  color: #a1a1aa;
}

@media screen and (max-width: 960px) {
  .business-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .toolbar-main {
    flex-direction: column;
    align-items: stretch;
  }

  .business-card--table {
    overflow-x: auto;
  }

  .batch-table {
    min-width: 1320rpx;
  }

  .toolbar-btn,
  .table-op-btn {
    width: 100%;
  }
}
</style>

<template>
  <AppShell>
    <view class="page audit-page">
      <view class="audit-card audit-card--toolbar">
        <view class="toolbar-title">
          <view class="toolbar-title__main">产品审核信息</view>
          <view class="toolbar-title__sub">管理员对待核验产品进行审核处理</view>
        </view>
      </view>

      <view class="audit-card audit-card--table">
        <view class="table-panel">
          <view class="table-head admin-product-audit-table">
            <view>序号</view>
            <view>生产批次</view>
            <view>产品名称</view>
            <view>批次状态</view>
            <view>审核状态</view>
            <view class="admin-product-audit-table__ops-head">操作</view>
          </view>

          <view v-if="items.length === 0" class="table-row admin-product-audit-table">
            <view>-</view>
            <view class="table-cell--strong">暂无待审核产品</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
            <view>-</view>
          </view>

          <view
            v-for="(item, index) in items"
            :key="item.productBatchId"
            class="table-row admin-product-audit-table"
          >
            <view>{{ index + 1 }}</view>
            <view class="table-cell--strong">{{ item.productionBatchNumber }}</view>
            <view>{{ item.productName }}</view>
            <view>{{ getProductStatusText(item.status) }}</view>
            <view>{{ getAuditStatusText(item.auditStatus) }}</view>
            <view class="table-ops audit-ops">
              <button class="table-op-btn" @click="goDetail(item.productBatchId, 'audits')">
                查看
              </button>
              <button class="table-op-btn table-op-btn--approve" @click="review(item.productBatchId, 2)">
                通过
              </button>
              <button class="table-op-btn table-op-btn--reject" @click="review(item.productBatchId, 3)">
                不通过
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
import { getProductStatusText } from '../../utils/product'

const items = ref([])

onShow(() => {
  loadData()
})

async function loadData() {
  try {
    items.value = await request({ url: '/adminproduction/product-audits' })
  } catch (error) {
    uni.showToast({ title: error?.message || '加载审核列表失败', icon: 'none' })
  }
}

async function review(id, status) {
  try {
    await request({
      url: `/adminproduction/product-audits/${id}/review`,
      method: 'POST',
      data: {
        status,
        reviewComment: status === 2 ? '审核通过' : '加工信息需补充完善'
      }
    })
    uni.showToast({ title: '处理成功', icon: 'success' })
    loadData()
  } catch (error) {
    uni.showToast({ title: error?.message || '处理失败', icon: 'none' })
  }
}

function getAuditStatusText(value) {
  const map = { 1: '待审核', 2: '已通过', 3: '已不通过' }
  return map[value] || '-'
}

function goDetail(id, from) {
  uni.navigateTo({ url: `/pages/admin/product-detail?id=${id}&from=${from}` })
}
</script>

<style lang="scss" scoped>
.audit-page {
  padding: 12rpx 0 40rpx;
}

.audit-card {
  background: #ffffff;
  border-radius: 22rpx;
  box-shadow: 0 10rpx 30rpx rgba(15, 23, 42, 0.06);
}

.audit-card--toolbar {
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

.audit-card--table {
  margin-top: 24rpx;
  overflow: hidden;
}

.table-panel {
  background: transparent;
  box-shadow: none;
  border-radius: 0;
}

.admin-product-audit-table {
  grid-template-columns: 0.5fr 1.2fr 1.1fr 0.95fr 0.9fr 1.5fr;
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

.audit-ops {
  justify-content: center;
  gap: 10rpx;
  flex-wrap: nowrap;
  width: fit-content;
  justify-self: center;
}

.table-op-btn {
  min-width: 96rpx;
  height: 58rpx;
  line-height: 58rpx;
  padding: 0 16rpx;
  border-radius: 12rpx;
  font-size: 24rpx;
  text-align: center;
  margin: 0;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.table-op-btn--approve {
  border-color: #fdba74;
  background: #fff7ed;
  color: #ea580c;
}

.table-op-btn--reject {
  border-color: #d4d4d8;
  background: #ffffff;
  color: #3f3f46;
}

.admin-product-audit-table__ops-head {
  justify-self: center;
  transform: translateX(10rpx);
}

@media screen and (max-width: 960px) {
  .audit-card--toolbar {
    padding: 30rpx 24rpx 28rpx;
  }

  .audit-card--table {
    overflow-x: auto;
  }

  .admin-product-audit-table {
    min-width: 1080rpx;
  }
}
</style>

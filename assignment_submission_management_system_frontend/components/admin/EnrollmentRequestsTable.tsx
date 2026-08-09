/* eslint-disable @typescript-eslint/no-explicit-any */
'use client';

import { useState } from 'react';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { ConfirmationDialog } from '@/components/ui/ConfirmationDialog';
import { EnrollmentRequestResponseDto } from '@/types/enrollment';
import { CheckCircle, XCircle, Eye } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';

interface EnrollmentRequestsTableProps {
  requests: EnrollmentRequestResponseDto[];
  onRefresh: () => void;
}

export function EnrollmentRequestsTable({ requests, onRefresh }: EnrollmentRequestsTableProps) {
  const [selectedRequest, setSelectedRequest] = useState<EnrollmentRequestResponseDto | null>(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);
  const [approveRequest, setApproveRequest] = useState<EnrollmentRequestResponseDto | null>(null);
  const [rejectRequest, setRejectRequest] = useState<EnrollmentRequestResponseDto | null>(null);
  const [isProcessing, setIsProcessing] = useState(false);

  const handleApprove = async (request: EnrollmentRequestResponseDto) => {
    setIsProcessing(true);
    try {
      await api.post(`/Admin/enrollment-requests/${request.id}/approve`, {});
      toast.success('Enrollment approved successfully');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to approve enrollment');
    } finally {
      setIsProcessing(false);
      setApproveRequest(null);
    }
  };

  const handleReject = async (request: EnrollmentRequestResponseDto) => {
    setIsProcessing(true);
    try {
      await api.delete(`/Admin/enrollment-requests/${request.id}`);
      toast.success('Enrollment rejected');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to reject enrollment');
    } finally {
      setIsProcessing(false);
      setRejectRequest(null);
    }
  };

  const columns: Column<EnrollmentRequestResponseDto>[] = [
    {
      key: 'studentName',
      label: 'Student',
      className: 'font-medium',
    },
    {
      key: 'className',
      label: 'Class',
    },
    {
      key: 'requestedAt',
      label: 'Requested',
      render: (item) => new Date(item.requestedAt).toLocaleDateString(),
    },
    {
      key: 'isApproved',
      label: 'Status',
      render: (item) => (
        <Badge variant={item.isApproved ? 'default' : 'outline'}>
          {item.isApproved ? 'Approved' : 'Pending'}
        </Badge>
      ),
    },
  ];

  const actions: Action<EnrollmentRequestResponseDto>[] = [
    {
      label: 'View Details',
      icon: <Eye className="h-4 w-4 mr-2" />,
      onClick: (item) => {
        setSelectedRequest(item);
        setIsDetailOpen(true);
      },
    },
    {
      label: 'Approve',
      icon: <CheckCircle className="h-4 w-4 mr-2" />,
      onClick: (item) => setApproveRequest(item),
      disabled: (item) => item.isApproved,
    },
    {
      label: 'Reject',
      icon: <XCircle className="h-4 w-4 mr-2" />,
      onClick: (item) => setRejectRequest(item),
      variant: 'destructive',
      disabled: (item) => item.isApproved,
    },
  ];

  return (
    <>
      <DataTable
        data={requests}
        columns={columns}
        actions={actions}
        keyExtractor={(item) => item.id}
        emptyMessage="No enrollment requests found."
      />

      {/* Detail Dialog */}
      <Dialog open={isDetailOpen} onOpenChange={setIsDetailOpen}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Enrollment Request Details</DialogTitle>
          </DialogHeader>
          {selectedRequest && (
            <div className="space-y-4">
              <div>
                <p className="text-sm font-medium">Student</p>
                <p>{selectedRequest.studentName}</p>
              </div>
              <div>
                <p className="text-sm font-medium">Class</p>
                <p>{selectedRequest.className}</p>
              </div>
              <div>
                <p className="text-sm font-medium">Requested At</p>
                <p>{new Date(selectedRequest.requestedAt).toLocaleString()}</p>
              </div>
              <div>
                <p className="text-sm font-medium">Status</p>
                <Badge variant={selectedRequest.isApproved ? 'default' : 'outline'}>
                  {selectedRequest.isApproved ? 'Approved' : 'Pending'}
                </Badge>
              </div>
              {selectedRequest.isApproved && selectedRequest.approvedAt && (
                <div>
                  <p className="text-sm font-medium">Approved At</p>
                  <p>{new Date(selectedRequest.approvedAt).toLocaleString()}</p>
                </div>
              )}
              <div className="flex gap-4 pt-4">
                {!selectedRequest.isApproved && (
                  <>
                    <Button onClick={() => setApproveRequest(selectedRequest)}>
                      <CheckCircle className="h-4 w-4 mr-2" /> Approve
                    </Button>
                    <Button variant="destructive" onClick={() => setRejectRequest(selectedRequest)}>
                      <XCircle className="h-4 w-4 mr-2" /> Reject
                    </Button>
                  </>
                )}
                <Button variant="outline" onClick={() => setIsDetailOpen(false)}>
                  Close
                </Button>
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>

      {/* Approve Confirmation */}
      <ConfirmationDialog
        open={!!approveRequest}
        onOpenChange={() => setApproveRequest(null)}
        title="Approve Enrollment"
        description={`Are you sure you want to approve "${approveRequest?.studentName}" to join "${approveRequest?.className}"?`}
        confirmLabel="Approve"
        onConfirm={() => approveRequest && handleApprove(approveRequest)}
        isLoading={isProcessing}
      />

      {/* Reject Confirmation */}
      <ConfirmationDialog
        open={!!rejectRequest}
        onOpenChange={() => setRejectRequest(null)}
        title="Reject Enrollment"
        description={`Are you sure you want to reject "${rejectRequest?.studentName}" from joining "${rejectRequest?.className}"?`}
        confirmLabel="Reject"
        variant="destructive"
        onConfirm={() => rejectRequest && handleReject(rejectRequest)}
        isLoading={isProcessing}
      />
    </>
  );
}
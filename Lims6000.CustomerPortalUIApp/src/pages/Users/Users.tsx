import React from 'react';
import { Shield, Plus, Search, Filter } from 'lucide-react';
import { NCCard, NCCardHeader, NCCardBody, NCButton, NCPrimaryButton, NCInput } from '../../components/base';

const Users: React.FC = () => {
  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div className="flex items-center gap-3">
          <Shield className="w-8 h-8 text-primary" />
          <div>
            <h1 className="text-2xl font-bold text-foreground">Users</h1>
            <p className="text-default-500">Manage user accounts and permissions</p>
          </div>
        </div>
        <NCPrimaryButton startContent={<Plus className="w-4 h-4" />}>
          Add User
        </NCPrimaryButton>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <NCCard>
          <NCCardBody className="flex items-center gap-4">
            <div className="w-12 h-12 bg-primary/10 rounded-lg flex items-center justify-center">
              <Shield className="w-6 h-6 text-primary" />
            </div>
            <div>
              <p className="text-2xl font-bold text-foreground">--</p>
              <p className="text-default-500">Total Users</p>
            </div>
          </NCCardBody>
        </NCCard>
        
        <NCCard>
          <NCCardBody className="flex items-center gap-4">
            <div className="w-12 h-12 bg-success/10 rounded-lg flex items-center justify-center">
              <Shield className="w-6 h-6 text-success" />
            </div>
            <div>
              <p className="text-2xl font-bold text-foreground">--</p>
              <p className="text-default-500">Active Users</p>
            </div>
          </NCCardBody>
        </NCCard>
        
        <NCCard>
          <NCCardBody className="flex items-center gap-4">
            <div className="w-12 h-12 bg-warning/10 rounded-lg flex items-center justify-center">
              <Shield className="w-6 h-6 text-warning" />
            </div>
            <div>
              <p className="text-2xl font-bold text-foreground">--</p>
              <p className="text-default-500">Admin Users</p>
            </div>
          </NCCardBody>
        </NCCard>
      </div>

      {/* Users Table */}
      <NCCard>
        <NCCardHeader className="flex flex-row items-center justify-between">
          <h2 className="text-lg font-semibold text-foreground">User List</h2>
          <div className="flex gap-2">
            <NCButton
              variant="flat"
              size="sm"
              startContent={<Filter className="w-4 h-4" />}
            >
              Filters
            </NCButton>
          </div>
        </NCCardHeader>
        <NCCardBody>
          <div className="flex flex-col sm:flex-row gap-4 mb-6">
            <div className="flex-1">
              <NCInput
                placeholder="Search users by name, email, or role..."
                startContent={<Search className="w-4 h-4 text-default-400" />}
              />
            </div>
          </div>

          {/* Placeholder for users table */}
          <div className="min-h-96 flex flex-col items-center justify-center text-center">
            <Shield className="w-16 h-16 text-default-300 mb-4" />
            <h3 className="text-xl font-semibold text-foreground mb-2">No Users Found</h3>
            <p className="text-default-500 mb-6 max-w-md">
              The users module is ready but needs to be connected to the API. 
              Once connected, user data will be displayed here.
            </p>
            <NCPrimaryButton startContent={<Plus className="w-4 h-4" />}>
              Add Your First User
            </NCPrimaryButton>
          </div>
        </NCCardBody>
      </NCCard>
    </div>
  );
};

export default Users;
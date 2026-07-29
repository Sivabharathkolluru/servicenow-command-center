import React, { useState, useEffect } from 'react';
import {
  Grid,
  Card,
  CardContent,
  CardHeader,
  TextField,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Button,
  Box,
  Chip,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  CircularProgress,
  Pagination,
} from '@mui/material';
import {
  BarChart,
  Bar,
  LineChart,
  Line,
  PieChart,
  Pie,
  Cell,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';
import {
  ErrorOutline,
  TrendingUp,
  CheckCircle,
  Warning,
  Clock,
} from '@mui/icons-material';
import { useIncidents } from '../../hooks/useIncidents';
import { useAuth } from '../../hooks/useAuth';
import { formatDistanceToNow } from 'date-fns';

/**
 * Incident Dashboard Component
 * 
 * Displays:
 * - Real-time incident metrics (Total, P1-P4, Assigned, Unassigned, etc.)
 * - Advanced filtering and search
 * - Charts (Trend, Priority Distribution, Aging, Daily Created vs Resolved)
 * - Incident table with pagination
 */

interface FilterState {
  priority: string;
  state: string;
  assignmentGroup: string;
  assignedTo: string;
  ci: string;
  searchQuery: string;
  dateRange: { start: string; end: string };
}

export default function IncidentDashboard() {
  const { user } = useAuth();
  const {
    incidents,
    metrics,
    loading,
    filters,
    setFilters,
    page,
    setPage,
    totalPages,
  } = useIncidents();

  const [localFilters, setLocalFilters] = useState<FilterState>({
    priority: '',
    state: 'open',
    assignmentGroup: '',
    assignedTo: '',
    ci: '',
    searchQuery: '',
    dateRange: { start: '', end: '' },
  });

  const priorityColors: Record<string, string> = {
    P1: '#C50F1F', // Red
    P2: '#FFB900', // Orange
    P3: '#107C10', // Green
    P4: '#005A9E', // Blue
  };

  const stateColors: Record<string, string> = {
    New: '#0078D4',
    'In Progress': '#0078D4',
    'On Hold': '#FFB900',
    Resolved: '#107C10',
    Closed: '#808080',
  };

  // Handle filter changes
  const handleFilterChange = (field: keyof FilterState, value: any) => {
    const updatedFilters = { ...localFilters, [field]: value };
    setLocalFilters(updatedFilters);
  };

  // Apply filters
  const handleApplyFilters = () => {
    setFilters({
      priority: localFilters.priority,
      state: localFilters.state,
      assignmentGroup: localFilters.assignmentGroup,
      assignedTo: localFilters.assignedTo,
      searchQuery: localFilters.searchQuery,
    });
    setPage(1);
  };

  // Reset filters
  const handleResetFilters = () => {
    const resetFilters: FilterState = {
      priority: '',
      state: 'open',
      assignmentGroup: '',
      assignedTo: '',
      ci: '',
      searchQuery: '',
      dateRange: { start: '', end: '' },
    };
    setLocalFilters(resetFilters);
    setFilters({});
    setPage(1);
  };

  if (loading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box sx={{ p: 3, backgroundColor: '#f5f5f5', minHeight: '100vh' }}>
      {/* Header */}
      <Box sx={{ mb: 4 }}>
        <h1 style={{ margin: 0, marginBottom: '8px', fontSize: '32px', fontWeight: 600 }}>
          Incident Dashboard
        </h1>
        <p style={{ margin: 0, color: '#666', fontSize: '14px' }}>
          Welcome back, {user?.name}. Real-time incident metrics and analytics.
        </p>
      </Box>

      {/* Key Metrics Cards */}
      <Grid container spacing={2} sx={{ mb: 3 }}>
        {/* Total Open Incidents */}
        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ height: '100%' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <div>
                  <p style={{ margin: '0 0 8px 0', color: '#666', fontSize: '12px', textTransform: 'uppercase' }}>
                    Total Open
                  </p>
                  <h2 style={{ margin: 0, fontSize: '32px', fontWeight: 700 }}>
                    {metrics?.totalOpen || 0}
                  </h2>
                </div>
                <ErrorOutline sx={{ fontSize: 40, color: '#0078D4', opacity: 0.6 }} />
              </Box>
            </CardContent>
          </Card>
        </Grid>

        {/* P1 Critical */}
        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ height: '100%', borderLeft: '4px solid #C50F1F' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <div>
                  <p style={{ margin: '0 0 8px 0', color: '#666', fontSize: '12px', textTransform: 'uppercase' }}>
                    P1 Critical
                  </p>
                  <h2 style={{ margin: 0, fontSize: '32px', fontWeight: 700, color: '#C50F1F' }}>
                    {metrics?.p1Count || 0}
                  </h2>
                </div>
                <ErrorOutline sx={{ fontSize: 40, color: '#C50F1F', opacity: 0.6 }} />
              </Box>
            </CardContent>
          </Card>
        </Grid>

        {/* SLA Breached */}
        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ height: '100%', borderLeft: '4px solid #FFB900' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <div>
                  <p style={{ margin: '0 0 8px 0', color: '#666', fontSize: '12px', textTransform: 'uppercase' }}>
                    SLA Breached
                  </p>
                  <h2 style={{ margin: 0, fontSize: '32px', fontWeight: 700, color: '#FFB900' }}>
                    {metrics?.slaBreached || 0}
                  </h2>
                </div>
                <Warning sx={{ fontSize: 40, color: '#FFB900', opacity: 0.6 }} />
              </Box>
            </CardContent>
          </Card>
        </Grid>

        {/* Resolved Today */}
        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ height: '100%', borderLeft: '4px solid #107C10' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <div>
                  <p style={{ margin: '0 0 8px 0', color: '#666', fontSize: '12px', textTransform: 'uppercase' }}>
                    Resolved Today
                  </p>
                  <h2 style={{ margin: 0, fontSize: '32px', fontWeight: 700, color: '#107C10' }}>
                    {metrics?.resolvedToday || 0}
                  </h2>
                </div>
                <CheckCircle sx={{ fontSize: 40, color: '#107C10', opacity: 0.6 }} />
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* Filters Section */}
      <Card sx={{ mb: 3 }}>
        <CardHeader title="Filters & Search" />
        <CardContent>
          <Grid container spacing={2}>
            <Grid item xs={12} sm={6} md={2}>
              <TextField
                fullWidth
                size="small"
                label="Search"
                placeholder="Incident #, Caller..."
                value={localFilters.searchQuery}
                onChange={(e) => handleFilterChange('searchQuery', e.target.value)}
              />
            </Grid>

            <Grid item xs={12} sm={6} md={2}>
              <FormControl fullWidth size="small">
                <InputLabel>Priority</InputLabel>
                <Select
                  value={localFilters.priority}
                  onChange={(e) => handleFilterChange('priority', e.target.value)}
                  label="Priority"
                >
                  <MenuItem value="">All</MenuItem>
                  <MenuItem value="P1">P1 - Critical</MenuItem>
                  <MenuItem value="P2">P2 - High</MenuItem>
                  <MenuItem value="P3">P3 - Medium</MenuItem>
                  <MenuItem value="P4">P4 - Low</MenuItem>
                </Select>
              </FormControl>
            </Grid>

            <Grid item xs={12} sm={6} md={2}>
              <FormControl fullWidth size="small">
                <InputLabel>State</InputLabel>
                <Select
                  value={localFilters.state}
                  onChange={(e) => handleFilterChange('state', e.target.value)}
                  label="State"
                >
                  <MenuItem value="">All</MenuItem>
                  <MenuItem value="New">New</MenuItem>
                  <MenuItem value="In Progress">In Progress</MenuItem>
                  <MenuItem value="On Hold">On Hold</MenuItem>
                  <MenuItem value="Resolved">Resolved</MenuItem>
                </Select>
              </FormControl>
            </Grid>

            <Grid item xs={12} sm={6} md={2}>
              <FormControl fullWidth size="small">
                <InputLabel>Assignment Group</InputLabel>
                <Select
                  value={localFilters.assignmentGroup}
                  onChange={(e) => handleFilterChange('assignmentGroup', e.target.value)}
                  label="Assignment Group"
                >
                  <MenuItem value="">All</MenuItem>
                  <MenuItem value="L1-Support">L1 Support</MenuItem>
                  <MenuItem value="L2-Support">L2 Support</MenuItem>
                  <MenuItem value="L3-Support">L3 Support</MenuItem>
                  <MenuItem value="Network">Network</MenuItem>
                </Select>
              </FormControl>
            </Grid>

            <Grid item xs={12} sm={6} md={4} sx={{ display: 'flex', gap: 1, alignItems: 'flex-end' }}>
              <Button
                variant="contained"
                onClick={handleApplyFilters}
                fullWidth
              >
                Apply Filters
              </Button>
              <Button
                variant="outlined"
                onClick={handleResetFilters}
                fullWidth
              >
                Reset
              </Button>
            </Grid>
          </Grid>
        </CardContent>
      </Card>

      {/* Charts Section */}
      <Grid container spacing={3} sx={{ mb: 3 }}>
        {/* Incident Trend */}
        <Grid item xs={12} md={6}>
          <Card>
            <CardHeader title="7-Day Incident Trend" />
            <CardContent>
              <ResponsiveContainer width="100%" height={300}>
                <LineChart data={metrics?.trendData || []}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="date" />
                  <YAxis />
                  <Tooltip />
                  <Line type="monotone" dataKey="opened" stroke="#0078D4" name="Opened" />
                  <Line type="monotone" dataKey="resolved" stroke="#107C10" name="Resolved" />
                </LineChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        </Grid>

        {/* Priority Distribution */}
        <Grid item xs={12} md={6}>
          <Card>
            <CardHeader title="Priority Distribution" />
            <CardContent>
              <ResponsiveContainer width="100%" height={300}>
                <PieChart>
                  <Pie
                    data={[
                      { name: 'P1', value: metrics?.p1Count || 0 },
                      { name: 'P2', value: metrics?.p2Count || 0 },
                      { name: 'P3', value: metrics?.p3Count || 0 },
                      { name: 'P4', value: metrics?.p4Count || 0 },
                    ]}
                    cx="50%"
                    cy="50%"
                    labelLine={false}
                    label={({ name, value }) => `${name}: ${value}`}
                    outerRadius={80}
                    fill="#8884d8"
                    dataKey="value"
                  >
                    <Cell fill="#C50F1F" />
                    <Cell fill="#FFB900" />
                    <Cell fill="#107C10" />
                    <Cell fill="#005A9E" />
                  </Pie>
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* Incidents Table */}
      <Card>
        <CardHeader 
          title={`Open Incidents (${incidents.length})`}
          action={
            <Pagination
              count={totalPages}
              page={page}
              onChange={(_, value) => setPage(value)}
              color="primary"
            />
          }
        />
        <CardContent sx={{ p: 0 }}>
          <TableContainer component={Paper}>
            <Table>
              <TableHead>
                <TableRow sx={{ backgroundColor: '#f5f5f5' }}>
                  <TableCell>Incident #</TableCell>
                  <TableCell>Short Description</TableCell>
                  <TableCell>Priority</TableCell>
                  <TableCell>State</TableCell>
                  <TableCell>Assigned To</TableCell>
                  <TableCell>Created</TableCell>
                  <TableCell>SLA Status</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {incidents.map((incident: any) => (
                  <TableRow key={incident.id} hover>
                    <TableCell>
                      <a href={`/incidents/${incident.id}`} style={{ color: '#0078D4', textDecoration: 'none' }}>
                        {incident.number}
                      </a>
                    </TableCell>
                    <TableCell>{incident.shortDescription}</TableCell>
                    <TableCell>
                      <Chip
                        label={incident.priority}
                        size="small"
                        sx={{
                          backgroundColor: priorityColors[incident.priority] || '#ccc',
                          color: 'white',
                          fontWeight: 600,
                        }}
                      />
                    </TableCell>
                    <TableCell>
                      <Chip
                        label={incident.state}
                        size="small"
                        sx={{
                          backgroundColor: stateColors[incident.state] || '#ccc',
                          color: 'white',
                        }}
                      />
                    </TableCell>
                    <TableCell>{incident.assignedTo || 'Unassigned'}</TableCell>
                    <TableCell>{formatDistanceToNow(new Date(incident.created), { addSuffix: true })}</TableCell>
                    <TableCell>
                      <Chip
                        label={incident.slaStatus}
                        size="small"
                        sx={{
                          backgroundColor:
                            incident.slaStatus === 'At Risk' ? '#FFB900' :
                            incident.slaStatus === 'Breached' ? '#C50F1F' :
                            '#107C10',
                          color: 'white',
                        }}
                      />
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
        </CardContent>
      </Card>
    </Box>
  );
}

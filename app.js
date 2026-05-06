const express = require('express');
const mongoose = require('mongoose');
const dotenv = require('dotenv');
const bodyParser = require('body-parser');
const authRoutes = require('./routes/auth');

dotenv.config();

const app = express();
app.use(bodyParser.json());
app.use('/api/auth', authRoutes);

// ... keep existing middleware and routes ...

module.exports = app;

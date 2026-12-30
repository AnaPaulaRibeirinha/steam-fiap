const catalog = db.getSiblingDB(process.env.MONGO_INITDB_DATABASE);
catalog.createUser({
  user: process.env.MONGO_APP_USER,
  pwd: process.env.MONGO_APP_PASSWORD,
  roles: [{ role: 'readWrite', db: catalog.getName() }]
});

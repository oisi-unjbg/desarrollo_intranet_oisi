connection.on("NewMessageG", function (UserId, Text, Where, Fecha, Name, Picture, GroupId, Date, Url) {
    shoNotificationMessageGr(Text, Name, Where, Picture, Url);
});

connection.on("NewFileUpload", function (NameFile, Name, Fecha, GroupId, GroupFileId, Reference, Url, Picture, Where, Text) {
    shoNotificationFileGr(Text, Name, Where, Picture, Url);
});


connection.on("NewUnitFile", function (TName, Text, Where, Picture, Url) {
    shoNotificationNewUnitFile(TName, Text, Where, Picture, Url);
});
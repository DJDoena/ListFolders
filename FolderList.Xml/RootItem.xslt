<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:template name="PrintItem">
		<xsl:param name="item" />
		<xsl:variable name="space">&#160;</xsl:variable>
		<li>
			<xsl:choose>
				<xsl:when test="$item/FullPath != ''">
					<span style="color: navy;"><xsl:value-of select="@Name"/></span>
					<xsl:value-of select="$space" /><xsl:value-of select="$space" /><xsl:value-of select="$space" /><xsl:value-of select="$space" /><xsl:value-of select="$space" /><span style="font-family: monospace;"><xsl:value-of select="$item/FullPath" /></span>
				</xsl:when>
				<xsl:otherwise>
					<xsl:value-of select="@Name"/>
				</xsl:otherwise>
			</xsl:choose>
			<xsl:call-template name="PrintItems">
				<xsl:with-param name="items" select="$item/Item" />
			</xsl:call-template>
		</li>
	</xsl:template>

	<xsl:template name="PrintItems">
		<xsl:param name="items" />
		<xsl:if test="count($items) > 0">
			<ul>
				<xsl:for-each select="$items">
					<xsl:call-template name="PrintItem">
						<xsl:with-param name="item" select="current()" />
					</xsl:call-template>
				</xsl:for-each>
			</ul>
		</xsl:if>
	</xsl:template>

	<xsl:template match="/">
		<html>
			<body>
				<xsl:call-template name="PrintItems">
					<xsl:with-param name="items" select="//doc/RootItem/Item" />
				</xsl:call-template>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>
